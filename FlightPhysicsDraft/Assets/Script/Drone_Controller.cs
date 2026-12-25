using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Flight controller. Turns pilot commands into four motor thrusts, and only those thrusts move the drone.
/// Tilt error sets a turn rate, turn-rate error sets a torque, and the mixer splits torque and lift between motors.
/// </summary>
[RequireComponent(typeof(Drone_Input))]
public class Drone_Controller : Drone_RigidBody
{
    #region Variables
    [Header("Control Properties")]
    [SerializeField] private float minMaxPitch = 30f;
    [SerializeField] private float minMaxRoll = 30f;
    [Tooltip("Degrees per second.")]
    [SerializeField] private float maxYawRate = 120f;
    [Tooltip("Metres per second.")]
    [SerializeField] private float maxClimbRate = 4f;
    [SerializeField] private float maxDescentRate = 2f;
    [Tooltip("How quickly the tilt target follows the keys, per second.")]
    [SerializeField] private float tiltSmoothing = 6f;

    [Header("Stabiliser Gains")]
    [SerializeField] private float tiltGain = 6f;
    [SerializeField] private float headingGain = 3f;
    [SerializeField] private float tiltRateGain = 14f;
    [SerializeField] private float yawRateGain = 6f;
    [SerializeField] private float rateIntegralGain = 8f;
    [SerializeField] private float heightGain = 1.5f;
    [SerializeField] private float climbGain = 3f;
    [SerializeField] private float climbIntegralGain = 1.5f;

    [Header("Airframe")]
    [Tooltip("How far mass sits from the centre about each axis, in metres. Sets the resistance to turning.")]
    [SerializeField] private Vector3 radiusOfGyration = new Vector3(0.0985f, 0.133f, 0.0985f);
    [Tooltip("How far the centre of mass sits below the motors, in metres.")]
    [SerializeField] private float massBelowMotors = 0.02f;
    [Tooltip("Air drag per m/s, and per (m/s) squared.")]
    [SerializeField] private float linearDrag = 0.15f;
    [SerializeField] private float quadraticDrag = 0.02f;

    const float maxTurnRate = 5f;
    const float autoLandRate = -0.7f;

    private List<Drone_Engine> engines;
    private Drone_Battery battery;
    private Drone_Wind wind;

    private Vector2 targetTilt; // x = pitch, y = roll, in degrees
    private float targetHeading;
    private bool holdHeading = true;
    private float targetHeight;
    private bool holdHeight = true;
    private Vector3 rateIntegral;
    private float climbIntegral;

    /// <summary>Where commands come from. Defaults to the keyboard; assign another source to fly from code.</summary>
    public IDroneInput InputSource { get; set; }
    public Vector3 Velocity { get => rb.linearVelocity; }
    public float StartHeight { get; private set; }
    #endregion

    #region main methods
    protected override void Awake()
    {
        base.Awake();
        InputSource = GetComponent<Drone_Input>();
        battery = GetComponent<Drone_Battery>();
        wind = GetComponent<Drone_Wind>();
        engines = GetComponentsInChildren<Drone_Engine>().ToList();

        Vector3 motorCentre = Vector3.zero;
        foreach (Drone_Engine engine in engines)
        {
            motorCentre += transform.InverseTransformPoint(engine.transform.position) / engines.Count;
        }
        rb.centerOfMass = motorCentre + Vector3.down * massBelowMotors;
        rb.inertiaTensorRotation = Quaternion.identity;
        rb.inertiaTensor = rb.mass * Vector3.Scale(radiusOfGyration, radiusOfGyration);

        // Drag is modelled below, relative to the wind.
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.maxAngularVelocity = 20f;

        foreach (Drone_Engine engine in engines)
        {
            engine.InitEngine(rb, rb.mass * Physics.gravity.magnitude / engines.Count);
        }
        StartHeight = targetHeight = transform.position.y;
        targetHeading = Heading();
    }
    #endregion

    #region custom method
    protected override void HandlePhysics()
    {
        float dt = Time.fixedDeltaTime;
        HandleDrag();
        Vector3 torque = HandleControls(dt);
        float lift = HandleHeight(dt);
        HandleEngines(lift, torque, dt);
    }

    protected virtual void HandleDrag()
    {
        Vector3 airspeed = rb.linearVelocity - (wind ? wind.Velocity : Vector3.zero);
        rb.AddForce(-airspeed * (linearDrag + quadraticDrag * airspeed.magnitude));
    }

    /// <summary>Returns the torque in the drone's axes that brings it to the commanded tilt and heading.</summary>
    protected virtual Vector3 HandleControls(float dt)
    {
        Vector2 tiltCommand = new Vector2(InputSource.Cyclic.y * minMaxPitch, -InputSource.Cyclic.x * minMaxRoll);
        targetTilt = Vector2.Lerp(targetTilt, tiltCommand, tiltSmoothing * dt);

        Vector3 turnRate = transform.InverseTransformDirection(rb.angularVelocity);

        // While turning, follow the current heading. Lock onto it once the turn has stopped.
        bool turning = !Mathf.Approximately(InputSource.Pedals, 0f);
        if (turning) { holdHeading = false; }
        else if (!holdHeading && Mathf.Abs(turnRate.y) < 0.35f)
        {
            holdHeading = true;
            targetHeading = Heading();
        }
        if (!holdHeading) { targetHeading = Heading(); }

        Quaternion target = Quaternion.Euler(targetTilt.x, targetHeading, targetTilt.y);
        Vector3 error = RotationVector(Quaternion.Inverse(rb.rotation) * target);

        Vector3 targetRate = Vector3.Scale(error, new Vector3(tiltGain, headingGain, tiltGain));
        targetRate.y += InputSource.Pedals * maxYawRate * Mathf.Deg2Rad;
        targetRate = ClampEach(targetRate, maxTurnRate);

        Vector3 rateError = targetRate - turnRate;
        rateIntegral = ClampEach(rateIntegral + rateError * (rateIntegralGain * dt), 3f);

        Vector3 acceleration = Vector3.Scale(rateError, new Vector3(tiltRateGain, yawRateGain, tiltRateGain)) + rateIntegral;
        return Vector3.Scale(acceleration, rb.inertiaTensor);
    }

    /// <summary>Returns the total thrust that holds height, or climbs at the commanded rate.</summary>
    protected virtual float HandleHeight(float dt)
    {
        float throttle = InputSource.Throttle;
        float climbRate = rb.linearVelocity.y;
        bool lowBattery = battery && battery.IsLow;

        if (lowBattery || !Mathf.Approximately(throttle, 0f)) { holdHeight = false; }
        else if (!holdHeight && Mathf.Abs(climbRate) < 0.3f)
        {
            holdHeight = true;
            targetHeight = rb.position.y;
        }

        float targetClimb;
        if (lowBattery) { targetClimb = autoLandRate; }
        else if (holdHeight) { targetClimb = Mathf.Clamp((targetHeight - rb.position.y) * heightGain, -maxDescentRate, maxClimbRate); }
        else { targetClimb = throttle * (throttle > 0f ? maxClimbRate : maxDescentRate); }

        float climbError = targetClimb - climbRate;
        climbIntegral = Mathf.Clamp(climbIntegral + climbError * climbIntegralGain * dt, -4f, 4f);
        float acceleration = Mathf.Clamp(climbError * climbGain + climbIntegral, -6f, 8f);

        // Tilting points some thrust sideways, so add thrust to keep the vertical part.
        float uprightness = Mathf.Max(0.5f, transform.up.y);
        return rb.mass * (Physics.gravity.magnitude + acceleration) / uprightness;
    }

    /// <summary>Splits lift and torque between the motors. When motors saturate, tilt wins over lift, and lift over yaw.</summary>
    protected virtual void HandleEngines(float lift, Vector3 torque, float dt)
    {
        float thrustScale = battery ? battery.ThrustScale : 1f;
        float sumX2 = engines.Sum(e => e.Arm.x * e.Arm.x);
        float sumZ2 = engines.Sum(e => e.Arm.z * e.Arm.z);

        float[] tilt = new float[engines.Count];
        float lowest = 0f;
        float highest = float.MaxValue;
        for (int i = 0; i < engines.Count; i++)
        {
            Vector3 arm = engines[i].Arm;
            tilt[i] = -arm.z * torque.x / sumZ2 + arm.x * torque.z / sumX2;
            lowest = Mathf.Max(lowest, -tilt[i]);
            highest = Mathf.Min(highest, engines[i].MaxThrust * thrustScale - tilt[i]);
        }
        float shared = Mathf.Clamp(lift / engines.Count, lowest, Mathf.Max(lowest, highest));

        float yawShare = 1f;
        float[] yaw = new float[engines.Count];
        for (int i = 0; i < engines.Count; i++)
        {
            yaw[i] = engines[i].SpinDirection * torque.y / (engines[i].TorquePerThrust * engines.Count);
            float thrust = shared + tilt[i];
            float room = yaw[i] > 0f ? engines[i].MaxThrust * thrustScale - thrust : thrust;
            if (Mathf.Abs(yaw[i]) > 1e-5f) { yawShare = Mathf.Min(yawShare, Mathf.Max(0f, room) / Mathf.Abs(yaw[i])); }
        }

        float power = 0f;
        for (int i = 0; i < engines.Count; i++)
        {
            engines[i].UpdateEngine(rb, shared + tilt[i] + yaw[i] * yawShare, thrustScale);
            power += engines[i].Power;
        }
        if (battery) { battery.Drain(power, dt); }
    }

    private float Heading()
    {
        Vector3 forward = transform.forward;
        return Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
    }

    /// <summary>Rotation as axis times angle in radians, taking the short way round.</summary>
    private static Vector3 RotationVector(Quaternion q)
    {
        if (q.w < 0f) { q = new Quaternion(-q.x, -q.y, -q.z, -q.w); }
        Vector3 v = new Vector3(q.x, q.y, q.z);
        float length = v.magnitude;
        return length < 1e-6f ? Vector3.zero : v / length * (2f * Mathf.Atan2(length, q.w));
    }

    private static Vector3 ClampEach(Vector3 v, float limit)
    {
        return new Vector3(Mathf.Clamp(v.x, -limit, limit), Mathf.Clamp(v.y, -limit, limit), Mathf.Clamp(v.z, -limit, limit));
    }
    #endregion
}
