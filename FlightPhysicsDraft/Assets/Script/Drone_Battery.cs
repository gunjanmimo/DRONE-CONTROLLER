using UnityEngine;

/// <summary>Battery that drains with motor power and loses voltage as it empties and under load.</summary>
public class Drone_Battery : MonoBehaviour
{
    #region Variables
    [SerializeField] private float capacityWattHours = 44f;
    [SerializeField] private float fullVoltage = 16.8f;
    [SerializeField] private float emptyVoltage = 13.2f;
    [Tooltip("Ohms. Causes the voltage to dip when the motors draw more current.")]
    [SerializeField] private float internalResistance = 0.03f;
    [Tooltip("Below this charge the drone lands by itself.")]
    [SerializeField, Range(0f, 1f)] private float landingReserve = 0.1f;

    private float energyWattHours;

    public float Charge { get => energyWattHours / capacityWattHours; }
    public float Voltage { get; private set; }
    public bool IsLow { get => Charge <= landingReserve; }
    public bool IsEmpty { get => energyWattHours <= 0f; }
    /// <summary>Thrust available compared with a full battery. Thrust follows voltage squared.</summary>
    public float ThrustScale
    {
        get
        {
            float ratio = Voltage / fullVoltage;
            return IsEmpty ? 0f : ratio * ratio;
        }
    }
    #endregion

    #region Main Methods
    private void Awake()
    {
        SetCharge(1f);
    }
    #endregion

    #region custom methods
    public void SetCharge(float charge)
    {
        energyWattHours = capacityWattHours * Mathf.Clamp01(charge);
        Voltage = Mathf.Lerp(emptyVoltage, fullVoltage, Charge);
    }

    public void Drain(float watts, float seconds)
    {
        float restingVoltage = Mathf.Lerp(emptyVoltage, fullVoltage, Charge);
        Voltage = restingVoltage - watts / restingVoltage * internalResistance;
        energyWattHours = Mathf.Max(0f, energyWattHours - watts * seconds / 3600f);
    }
    #endregion
}
