using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

/// <summary>Runs the delivery loop: offer a job, wait for the pickup, wait for the delivery, pay, repeat.
/// The clock runs from accepting a job until its delivery. Being late cuts the pay a little more every second.</summary>
[RequireComponent(typeof(Wallet))]
public class DeliveryManager : MonoBehaviour
{
    public enum Stage { Offered, ToPickup, ToDropOff }

    #region Variables
    [Header("Scene References")]
    [SerializeField] private PlayerInput pilot;
    [SerializeField] private DeliveryMarker marker;
    [SerializeField] private GameObject boxPrefab;

    [Header("Pay (euro cents)")]
    [SerializeField] private int basePay = 400;
    [SerializeField] private float payPerMetre = 2f;
    [SerializeField] private float shortestTrip = 120f;

    [Header("Time Limit")]
    [Tooltip("Seconds every job gets for climbing, landing and loading.")]
    [SerializeField] private float baseTime = 75f;
    [Tooltip("Metres per second. Extra time for the distance, at this pace.")]
    [SerializeField] private float expectedPace = 8f;
    [Tooltip("Share of the pay lost for every second of delay.")]
    [SerializeField] private float payLostPerSecond = 0.02f;

    [Header("Loading and Unloading")]
    [Tooltip("Seconds the drone must stay on the stand.")]
    [SerializeField] private float handlingTime = 1.5f;
    [Tooltip("Where the box hangs, relative to the drone.")]
    [SerializeField] private Vector3 boxOffset = new Vector3(0f, -0.085f, 0f);

    [Header("Marker Colours")]
    [SerializeField] private Color pickupColor = new Color(0.2f, 0.7f, 1f);
    [SerializeField] private Color dropOffColor = new Color(0.3f, 1f, 0.4f);

    const float deliveredBoxLifetime = 20f;

    private DeliveryLocation[] locations;
    private Rigidbody drone;
    private Drone_Battery battery;
    private InputAction acceptAction;
    private GameObject box;
    private Wallet wallet;
    private float handledFor;

    public Stage CurrentStage { get; private set; }
    public DeliveryJob Job { get; private set; }
    /// <summary>Where to fly now: the shop until the box is on board, then the customer.</summary>
    public DeliveryLocation Target { get => CurrentStage == Stage.ToDropOff ? Job.DropOff : Job.Pickup; }
    public float DistanceToTarget { get => Target.DistanceFrom(drone.position); }
    /// <summary>How the drone is doing over the target stand.</summary>
    public LandingState Landing { get => Target.Check(drone); }
    /// <summary>0 to 1 while loading or unloading.</summary>
    public float HandlingProgress { get => handledFor / handlingTime; }

    /// <summary>Seconds until the job is late. Negative once it is.</summary>
    public float TimeLeft { get; private set; }
    /// <summary>What the job pays if it is delivered now, in euro cents.</summary>
    public int PayNow { get => Mathf.RoundToInt(Job.Pay * Mathf.Clamp01(1f + Mathf.Min(TimeLeft, 0f) * payLostPerSecond)); }

    /// <summary>The finished job and the euro cents it earned.</summary>
    public event Action<DeliveryJob, int> Delivered;
    #endregion

    #region Main Methods
    private void Start()
    {
        wallet = GetComponent<Wallet>();
        locations = GetComponentsInChildren<DeliveryLocation>();
        drone = pilot.GetComponent<Rigidbody>();
        battery = pilot.GetComponent<Drone_Battery>();
        // An event, not WasPressedThisFrame: the Unity editor can miss the Return key when it is polled.
        acceptAction = pilot.actions["AcceptJob"];
        acceptAction.performed += OnAccept;
        OfferJob();
    }

    private void OnDestroy()
    {
        if (acceptAction != null) { acceptAction.performed -= OnAccept; }
    }

    private void Update()
    {
        if (CurrentStage == Stage.Offered)
        {
            TimeLeft = TimeLimit(Job);
            return;
        }

        TimeLeft -= Time.deltaTime;
        LandingState landing = Landing;
        marker.ShowBeam(landing == LandingState.Away);
        handledFor = landing == LandingState.Ready ? handledFor + Time.deltaTime : 0f;
        if (handledFor < handlingTime) { return; }

        handledFor = 0f;
        if (CurrentStage == Stage.ToPickup) { LoadBox(); }
        else { CompleteJob(); }
    }
    #endregion

    #region custom methods
    /// <summary>Picks a random shop and a customer far enough away from it.</summary>
    public DeliveryJob CreateJob()
    {
        DeliveryLocation pickup = PickRandom(locations.Where(l => l.SendsOrders));
        DeliveryLocation dropOff = PickRandom(locations.Where(l => l != pickup && pickup.DistanceFrom(l.transform.position) >= shortestTrip));
        string item = pickup.Items[Random.Range(0, pickup.Items.Length)];
        // Rounded to 10 cents.
        int pay = basePay + Mathf.RoundToInt(pickup.DistanceFrom(dropOff.transform.position) * payPerMetre / 10f) * 10;
        return new DeliveryJob(pickup, dropOff, item, pay);
    }

    /// <summary>Time to fly from here to the pickup and on to the drop-off.</summary>
    private float TimeLimit(DeliveryJob job)
    {
        return baseTime + (job.Pickup.DistanceFrom(drone.position) + job.Distance) / expectedPace;
    }

    private void OfferJob()
    {
        Job = CreateJob();
        TimeLeft = TimeLimit(Job);
        CurrentStage = Stage.Offered;
        marker.Hide();
    }

    private void OnAccept(InputAction.CallbackContext context)
    {
        AcceptJob();
    }

    /// <summary>Takes the offered job. Does nothing while a job is already running.</summary>
    public void AcceptJob()
    {
        if (CurrentStage != Stage.Offered) { return; }
        CurrentStage = Stage.ToPickup;
        box = Instantiate(boxPrefab);
        PutOnShelf(Job.Pickup);
        marker.Show(Target, pickupColor);
    }

    private void LoadBox()
    {
        box.transform.SetParent(drone.transform);
        box.transform.SetLocalPositionAndRotation(boxOffset, Quaternion.identity);
        battery.Carrying = true;
        // Lift a landed drone, so that the box under it is not stuck in the deck.
        float boxDepth = box.transform.localScale.y / 2f - boxOffset.y;
        Vector3 position = drone.position;
        position.y = Mathf.Max(position.y, Target.transform.position.y + boxDepth);
        drone.position = position;
        CurrentStage = Stage.ToDropOff;
        marker.Show(Target, dropOffColor);
    }

    private void CompleteJob()
    {
        PutOnShelf(Job.DropOff);
        battery.Carrying = false;
        Destroy(box, deliveredBoxLifetime);

        DeliveryJob finished = Job;
        int earned = PayNow;
        wallet.Add(earned);
        OfferJob();
        Delivered?.Invoke(finished, earned);
    }

    private void PutOnShelf(DeliveryLocation location)
    {
        Transform shelf = location.ParcelSpot;
        box.transform.SetParent(null);
        float halfHeight = box.transform.localScale.y / 2f;
        box.transform.SetPositionAndRotation(shelf.position + Vector3.up * halfHeight, shelf.rotation);
    }

    private static DeliveryLocation PickRandom(IEnumerable<DeliveryLocation> options)
    {
        DeliveryLocation[] list = options.ToArray();
        return list[Random.Range(0, list.Length)];
    }
    #endregion
}
