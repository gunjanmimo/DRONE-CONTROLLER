using System;
using UnityEngine;

/// <summary>Charges a drone that stands on a charging station, bills the energy, and tows the drone when its battery is empty.</summary>
public class ChargingService : MonoBehaviour
{
    #region Variables
    [SerializeField] private Drone_Battery battery;
    [SerializeField] private Wallet wallet;
    [SerializeField] private DeliveryMarker marker;
    [SerializeField] private Color markerColor = new Color(1f, 0.8f, 0.2f);

    // A nearly full battery is left alone, so standing on the deck does not start tiny charges.
    const float startBelow = 0.95f;
    const float towDelay = 3f;
    // For a drone that cannot come to rest, for example against a slope.
    const float longestWait = 30f;

    private ChargingStation[] stations;
    private Rigidbody drone;
    private float restedFor;
    private float emptyFor;

    public ChargingStation Nearest { get; private set; }
    public float DistanceToNearest { get => Nearest.DistanceFrom(drone.position); }
    public bool IsCharging { get; private set; }
    /// <summary>Above a charging station with room in the battery.</summary>
    public bool CanDock { get; private set; }
    /// <summary>kWh added since charging started.</summary>
    public float SessionEnergy { get; private set; }
    /// <summary>Euro cents billed since charging started.</summary>
    public int SessionCost { get; private set; }

    /// <summary>kWh charged and what it cost in euro cents.</summary>
    public event Action<float, int> Charged;
    /// <summary>Where the drone was towed to and the fee in euro cents.</summary>
    public event Action<ChargingStation, int> Towed;
    #endregion

    #region Main Methods
    private void Awake()
    {
        stations = GetComponentsInChildren<ChargingStation>();
        drone = battery.GetComponent<Rigidbody>();
        FindNearest();
    }

    private void Update()
    {
        FindNearest();
        ShowMarker();
        LandingState landing = Nearest.Check(drone);
        bool docked = battery.IsResting && landing == LandingState.Ready;
        CanDock = landing != LandingState.Away && battery.Share < startBelow;
        HandleCharging(docked, landing == LandingState.Away || landing == LandingState.TooHigh);
        HandleTow(docked);
    }
    #endregion

    #region custom methods
    private void FindNearest()
    {
        Nearest = stations[0];
        foreach (ChargingStation station in stations)
        {
            if (station.DistanceFrom(drone.position) < Nearest.DistanceFrom(drone.position)) { Nearest = station; }
        }
    }

    private void ShowMarker()
    {
        if (!battery.IsLow || IsCharging) { marker.Hide(); return; }
        marker.Show(Nearest, markerColor);
        marker.ShowBeam(Nearest.Check(drone) == LandingState.Away);
    }

    private void HandleCharging(bool docked, bool left)
    {
        if (!IsCharging)
        {
            if (!docked || battery.Share >= startBelow) { return; }
            IsCharging = true;
            SessionEnergy = 0f;
            SessionCost = 0;
        }

        EnergySettings settings = battery.Settings;
        if (docked)
        {
            SessionEnergy += battery.AddCharge(settings.capacity * Time.deltaTime / settings.fullChargeTime);
            // Bill the difference in whole cents, so rounding never adds up.
            int cost = Mathf.RoundToInt(SessionEnergy * settings.pricePerKwh);
            wallet.Spend(cost - SessionCost);
            SessionCost = cost;
        }

        if (!left && battery.Share < 1f) { return; }
        IsCharging = false;
        Charged?.Invoke(SessionEnergy, SessionCost);
    }

    private void HandleTow(bool docked)
    {
        if (battery.HasPower || docked)
        {
            restedFor = 0f;
            emptyFor = 0f;
            return;
        }

        emptyFor += Time.deltaTime;
        restedFor = battery.IsResting ? restedFor + Time.deltaTime : 0f;
        if (restedFor < towDelay && emptyFor < longestWait) { return; }

        // High enough for a parcel under the drone.
        drone.position = Nearest.transform.position + Vector3.up * 0.25f;
        drone.linearVelocity = Vector3.zero;
        emptyFor = 0f;
        restedFor = 0f;
        wallet.Spend(battery.Settings.towFee);
        Towed?.Invoke(Nearest, battery.Settings.towFee);
    }
    #endregion
}
