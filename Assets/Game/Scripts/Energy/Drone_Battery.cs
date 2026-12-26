using UnityEngine;

/// <summary>Drains with the way the drone flies. Once empty, it needs some charge before the drone can fly again.</summary>
[RequireComponent(typeof(Rigidbody))]
public class Drone_Battery : MonoBehaviour
{
    #region Variables
    [SerializeField] private EnergySettings settings;

    const float secondsPerHour = 3600f;

    private Rigidbody rb;
    private Drone_Controller drone;
    private bool touching;

    public EnergySettings Settings { get => settings; }
    /// <summary>kWh left.</summary>
    public float Charge { get; private set; }
    /// <summary>0 to 1.</summary>
    public float Share { get => Charge / settings.capacity; }
    public bool IsLow { get => Share < settings.lowShare; }
    /// <summary>False from running empty until it is charged enough to fly.</summary>
    public bool HasPower { get; private set; } = true;
    /// <summary>Standing still on something.</summary>
    public bool IsResting { get; private set; }
    /// <summary>Set while a parcel is on board.</summary>
    public bool Carrying { get; set; }
    /// <summary>Metres of level flight left at the current speed limit.</summary>
    public float Range
    {
        get
        {
            float hours = Charge / settings.FlightPower(drone.SpeedLimit, 0f, Carrying);
            return hours * drone.SpeedLimit * 1000f;
        }
    }
    #endregion

    #region Main Methods
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        drone = GetComponent<Drone_Controller>();
        Charge = settings.capacity;
    }

    private void FixedUpdate()
    {
        IsResting = touching && rb.linearVelocity.magnitude < 0.3f;
        touching = false;

        float power = IsResting ? settings.standby : settings.FlightPower(drone.Speed, rb.linearVelocity.y, Carrying);
        Charge = Mathf.Max(0f, Charge - power * Time.deltaTime / secondsPerHour);
        if (Charge <= 0f) { HasPower = false; }
    }

    private void OnCollisionStay(Collision collision)
    {
        touching = true;
    }
    #endregion

    #region custom methods
    /// <summary>Adds up to this many kWh and returns how much fitted in.</summary>
    public float AddCharge(float amount)
    {
        float added = Mathf.Min(amount, settings.capacity - Charge);
        Charge += added;
        if (Share >= settings.restartShare) { HasPower = true; }
        return added;
    }
    #endregion
}
