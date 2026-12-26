using UnityEngine;

/// <summary>
/// Flies the drone: engines, lean and turn, and the speed limit the player sets.
/// With an empty battery it ignores the player and comes down level.
/// </summary>
[RequireComponent(typeof(Drone_Input), typeof(Drone_Battery))]
public class Drone_Controller : Drone_RigidBody
{
    #region Variables
    [Header("Control Properties")]
    [SerializeField] private float minMaxPitch = 30f;
    [SerializeField] private float minMaxRoll = 30f;
    [SerializeField] private float yawPower = 4f;
    [SerializeField] private float lerpSpeed = 2f;

    [Header("Speed Limit (km/h)")]
    [SerializeField] private float speedLimit = 40f;
    [SerializeField] private float lowestLimit = 20f;
    [SerializeField] private float highestLimit = 100f;
    [SerializeField] private float limitStep = 20f;

    const float msToKmh = 3.6f;
    // Sinks at about 3.5 m/s.
    const float emergencyThrottle = -0.2f;

    private Drone_Input input;
    private Drone_Battery battery;
    private Drone_Engine[] engines;
    private float yaw;
    private float finalPitch;
    private float finalRoll;
    private float finalYaw;

    /// <summary>Highest level speed at full lean, in km/h.</summary>
    public float SpeedLimit { get => speedLimit; }
    /// <summary>Current speed over the ground, in km/h.</summary>
    public float Speed { get => new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude * msToKmh; }
    #endregion

    #region Main Methods
    private void Start()
    {
        input = GetComponent<Drone_Input>();
        battery = GetComponent<Drone_Battery>();
        engines = GetComponentsInChildren<Drone_Engine>();
        foreach (Camera view in GetComponentsInChildren<Camera>())
        {
            view.gameObject.AddComponent<Drone_Camera>().Follow(transform);
        }
    }
    #endregion

    #region Input Methods
    private void OnSpeedUp()
    {
        ChangeSpeedLimit(limitStep);
    }

    private void OnSpeedDown()
    {
        ChangeSpeedLimit(-limitStep);
    }
    #endregion

    #region custom methods
    protected override void HandlePhysics()
    {
        HandleEngines();
        HandleSpeed();
        HandleControls();
    }

    private void HandleEngines()
    {
        foreach (Drone_Engine engine in engines)
        {
            engine.UpdateEngine(rb, battery.HasPower ? input.Throttle : emergencyThrottle);
        }
    }

    /// <summary>
    /// Leaning alone settles at one fixed speed, where the sideways lift equals the drag.
    /// This adds or takes away push so that full lean settles at the speed limit instead.
    /// </summary>
    private void HandleSpeed()
    {
        float fullLean = Mathf.Sin(minMaxPitch * Mathf.Deg2Rad);
        Vector3 lean = new Vector3(transform.up.x, 0f, transform.up.z) / fullLean;
        float leanAcceleration = Physics.gravity.magnitude * fullLean;
        float neededAcceleration = speedLimit / msToKmh * rb.linearDamping;
        rb.AddForce(Vector3.ClampMagnitude(lean, 1f) * (neededAcceleration - leanAcceleration), ForceMode.Acceleration);
    }

    private void HandleControls()
    {
        Vector2 cyclic = battery.HasPower ? input.Cyclic : Vector2.zero;
        float pitch = cyclic.y * minMaxPitch;
        float roll = -cyclic.x * minMaxRoll;
        if (battery.HasPower) { yaw += input.Pedals * yawPower; }

        finalPitch = Mathf.Lerp(finalPitch, pitch, Time.deltaTime * lerpSpeed);
        finalRoll = Mathf.Lerp(finalRoll, roll, Time.deltaTime * lerpSpeed);
        finalYaw = Mathf.Lerp(finalYaw, yaw, Time.deltaTime * lerpSpeed);

        rb.MoveRotation(Quaternion.Euler(finalPitch, finalYaw, finalRoll));
    }

    private void ChangeSpeedLimit(float change)
    {
        speedLimit = Mathf.Clamp(speedLimit + change, lowestLimit, highestLimit);
    }
    #endregion
}
