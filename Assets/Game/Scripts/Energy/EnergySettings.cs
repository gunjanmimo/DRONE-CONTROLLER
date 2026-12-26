using UnityEngine;

/// <summary>Everything that decides how fast the battery drains and what energy costs.</summary>
[CreateAssetMenu(menuName = "Drone Delivery/Energy Settings")]
public class EnergySettings : ScriptableObject
{
    [Header("Battery")]
    [Tooltip("kWh when full.")]
    public float capacity = 0.8f;
    [Tooltip("Share of a full battery needed to fly again after it ran empty.")]
    [Range(0f, 1f)] public float restartShare = 0.1f;
    [Tooltip("Share below which the battery counts as low.")]
    [Range(0f, 1f)] public float lowShare = 0.3f;

    [Header("Power Use (kW)")]
    public float standby = 0.1f;
    public float hover = 3.5f;
    [Tooltip("Added at 100 km/h. Grows with the square of the speed.")]
    public float at100Kmh = 5f;
    [Tooltip("Added for every metre per second of climb.")]
    public float perClimbSpeed = 0.5f;
    [Tooltip("Added while carrying a parcel.")]
    public float parcel = 0.8f;

    [Header("Charging")]
    [Tooltip("Euro cents per kWh.")]
    public float pricePerKwh = 300f;
    [Tooltip("Seconds from empty to full.")]
    public float fullChargeTime = 20f;

    [Header("Towing")]
    [Tooltip("Euro cents for a tow to the nearest charger.")]
    public int towFee = 800;

    /// <summary>Power for flying, in kW.</summary>
    /// <param name="speed">km/h over the ground.</param>
    /// <param name="climb">m/s upwards. Going down saves nothing.</param>
    public float FlightPower(float speed, float climb, bool carrying)
    {
        float share = speed / 100f;
        return hover + at100Kmh * share * share + perClimbSpeed * Mathf.Max(climb, 0f) + (carrying ? parcel : 0f);
    }
}
