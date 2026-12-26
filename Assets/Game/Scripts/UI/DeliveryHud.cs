using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Shows the balance, the current job, the time left, and an arrow to the target.</summary>
public class DeliveryHud : MonoBehaviour
{
    #region Variables
    [SerializeField] private DeliveryManager deliveries;
    [SerializeField] private Wallet wallet;
    [SerializeField] private Transform drone;
    [SerializeField] private HudMessage message;

    [Header("Elements")]
    [SerializeField] private Text balanceText;
    [SerializeField] private RectTransform jobCard;
    [SerializeField] private Text jobTitle;
    [SerializeField] private Text jobDetails;
    [SerializeField] private Text jobHint;
    [SerializeField] private HudBar progressBar;
    [SerializeField] private GameObject compass;
    [SerializeField] private RectTransform arrow;
    [SerializeField] private Text distanceText;
    [SerializeField] private Text timeText;

    [Header("Colours")]
    [SerializeField] private Color onTimeColor = Color.white;
    [SerializeField] private Color hurryColor = new Color(1f, 0.82f, 0.3f);
    [SerializeField] private Color lateColor = new Color(1f, 0.4f, 0.35f);
    [SerializeField] private Color paidColor = new Color(0.4f, 1f, 0.5f);

    const float hurrySeconds = 15f;
    private InputAction click;
    #endregion

    #region Main Methods
    private void OnEnable()
    {
        deliveries.Delivered += ShowPayment;
        click = new InputAction(type: InputActionType.Button, binding: "<Mouse>/leftButton");
        click.performed += OnClick;
        click.Enable();
    }

    private void OnDisable()
    {
        deliveries.Delivered -= ShowPayment;
        click.Dispose();
    }

    // After the drone and the delivery loop have moved on for this frame.
    private void LateUpdate()
    {
        DeliveryJob job = deliveries.Job;
        if (job == null) { return; }

        balanceText.text = HudFormat.Money(wallet.Balance);
        balanceText.color = wallet.Balance < 0 ? lateColor : onTimeColor;
        progressBar.Show(deliveries.HandlingProgress, paidColor);

        bool offered = deliveries.CurrentStage == DeliveryManager.Stage.Offered;
        compass.SetActive(!offered);
        if (offered)
        {
            jobTitle.text = $"New request: {job.Item}";
            jobDetails.text = $"From: {job.Pickup.DisplayName}\nTo: {job.DropOff.DisplayName}\n"
                            + $"{deliveries.DistanceToTarget:0} m to pickup, then {job.Distance:0} m\nPays {HudFormat.Money(job.Pay)} within {HudFormat.Clock(deliveries.TimeLeft)}";
            jobHint.text = "Press Enter or click here";
            return;
        }

        bool toPickup = deliveries.CurrentStage == DeliveryManager.Stage.ToPickup;
        jobTitle.text = toPickup ? $"Pick up {job.Item}" : $"Deliver {job.Item}";
        jobDetails.text = $"{(toPickup ? "At" : "To")}: {deliveries.Target.DisplayName}\n"
                        + (deliveries.TimeLeft < 0f ? $"Late! Pays {HudFormat.Money(deliveries.PayNow)} of {HudFormat.Money(job.Pay)}" : $"Pays {HudFormat.Money(job.Pay)}");
        jobHint.text = Hint(toPickup);
        distanceText.text = $"{deliveries.DistanceToTarget:0} m";
        timeText.text = HudFormat.Clock(deliveries.TimeLeft);
        timeText.color = deliveries.TimeLeft < 0f ? lateColor : deliveries.TimeLeft < hurrySeconds ? hurryColor : onTimeColor;
        arrow.localRotation = HudFormat.Arrow(drone, deliveries.Target.transform.position);
    }
    #endregion

    #region custom methods
    /// <summary>Clicking anywhere on the request accepts it.</summary>
    private void OnClick(InputAction.CallbackContext context)
    {
        if (RectTransformUtility.RectangleContainsScreenPoint(jobCard, Mouse.current.position.ReadValue()))
        {
            deliveries.AcceptJob();
        }
    }

    private string Hint(bool toPickup)
    {
        switch (deliveries.Landing)
        {
            case LandingState.Away: return "Follow the arrow to the beam";
            case LandingState.TooHigh: return "Land on the stand";
            case LandingState.TooFast: return "Slow down";
            default: return toPickup ? "Loading..." : "Unloading...";
        }
    }

    private void ShowPayment(DeliveryJob job, int earned)
    {
        int lost = job.Pay - earned;
        string text = lost > 0
            ? $"Late delivery  +{HudFormat.Money(earned)}  ({HudFormat.Money(lost)} lost)"
            : $"Delivered on time!  +{HudFormat.Money(earned)}";
        message.Show(text, lost > 0 ? hurryColor : paidColor);
    }
    #endregion
}
