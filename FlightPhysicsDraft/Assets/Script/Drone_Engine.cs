using UnityEngine;

/// <summary>One motor and propeller: lagged thrust at its own position, plus the reaction torque that yaws the drone.</summary>
[RequireComponent(typeof(BoxCollider))]
public class Drone_Engine : MonoBehaviour, IEngine
{
    #region Variables
    [Header("Engine Properties")]
    [Tooltip("Newtons at full battery.")]
    [SerializeField] private float maxThrust = 6f;
    [Tooltip("Seconds to cover 63% of a thrust change.")]
    [SerializeField] private float responseTime = 0.05f;
    [Tooltip("Yaw torque in newton metres per newton of thrust.")]
    [SerializeField] private float torquePerThrust = 0.016f;
    [SerializeField] private float propellerRadius = 0.127f;
    [Tooltip("Share of battery power that becomes useful airflow.")]
    [SerializeField, Range(0.1f, 1f)] private float efficiency = 0.5f;

    [Header("Propeller Properties")]
    [SerializeField] private Transform propeller;
    [Tooltip("Slower than a real propeller, so the blades stay readable on screen.")]
    [SerializeField] private float visualRpmAtFullThrust = 2500f;

    const float airDensity = 1.225f;

    public float MaxThrust { get => maxThrust; }
    public float TorquePerThrust { get => torquePerThrust; }
    public float Thrust { get; private set; }
    /// <summary>+1 or -1. Diagonal motors spin the same way, so their torques cancel in hover.</summary>
    public float SpinDirection { get; private set; } = 1f;
    /// <summary>Position relative to the centre of mass, in the drone's axes.</summary>
    public Vector3 Arm { get; private set; }
    /// <summary>Electrical power in watts, from momentum theory.</summary>
    public float Power
    {
        get
        {
            float discArea = Mathf.PI * propellerRadius * propellerRadius;
            return Mathf.Pow(Thrust, 1.5f) / Mathf.Sqrt(2f * airDensity * discArea) / efficiency;
        }
    }
    #endregion

    #region Interface Methods
    public void InitEngine(Rigidbody rb, float initialThrust)
    {
        Arm = rb.transform.InverseTransformPoint(transform.position) - rb.centerOfMass;
        SpinDirection = Mathf.Sign(Arm.x * Arm.z);
        Thrust = Mathf.Clamp(initialThrust, 0f, maxThrust);
    }

    public void UpdateEngine(Rigidbody rb, float commandedThrust, float thrustScale)
    {
        float target = Mathf.Clamp(commandedThrust, 0f, maxThrust * thrustScale);
        Thrust += (target - Thrust) * (1f - Mathf.Exp(-Time.fixedDeltaTime / responseTime));

        rb.AddForceAtPosition(transform.up * Thrust, transform.position);
        rb.AddTorque(transform.up * (SpinDirection * Thrust * torquePerThrust));
    }
    #endregion

    #region Main Methods
    private void Update()
    {
        if (!propeller) { return; }
        // Thrust grows with the square of propeller speed. The blades turn against the reaction torque.
        float speed = visualRpmAtFullThrust * 6f * Mathf.Sqrt(Thrust / maxThrust);
        propeller.Rotate(Vector3.up * (-SpinDirection * speed * Time.deltaTime));
    }
    #endregion
}
