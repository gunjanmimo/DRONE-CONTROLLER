using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the speed, the battery and the way to the nearest charger.</summary>
public class FlightHud : MonoBehaviour
{
    #region Variables
    [SerializeField] private Drone_Controller drone;
    [SerializeField] private Drone_Battery battery;
    [SerializeField] private ChargingService charging;
    [SerializeField] private HudMessage message;

    [Header("Speed")]
    [SerializeField] private Text speedText;
    [SerializeField] private Text limitText;

    [Header("Battery")]
    [SerializeField] private Text chargeText;
    [SerializeField] private Text rangeText;
    [SerializeField] private HudBar chargeBar;
    [SerializeField] private RectTransform chargerArrow;
    [SerializeField] private Text chargerText;

    [Header("Colours")]
    [SerializeField] private Color fullColor = new Color(0.4f, 1f, 0.5f);
    [SerializeField] private Color lowColor = new Color(1f, 0.82f, 0.3f);
    [SerializeField] private Color criticalColor = new Color(1f, 0.4f, 0.35f);

    const float criticalShare = 0.1f;
    private bool warnedLow;
    private bool warnedEmpty;
    #endregion

    #region Main Methods
    private void OnEnable()
    {
        charging.Charged += ShowBill;
        charging.Towed += ShowTow;
    }

    private void OnDisable()
    {
        charging.Charged -= ShowBill;
        charging.Towed -= ShowTow;
    }

    private void LateUpdate()
    {
        speedText.text = $"{drone.Speed:0} km/h";
        limitText.text = $"Limit {drone.SpeedLimit:0} km/h";

        Color color = battery.Share < criticalShare ? criticalColor : battery.IsLow ? lowColor : fullColor;
        chargeText.text = $"{Mathf.CeilToInt(battery.Share * 100f)}%";
        chargeText.color = color;
        chargeBar.Show(battery.Share, color);

        chargerArrow.gameObject.SetActive(!charging.IsCharging);
        if (charging.IsCharging)
        {
            rangeText.text = "Charging...";
            chargerText.text = $"{HudFormat.Energy(charging.SessionEnergy)}   {HudFormat.Money(charging.SessionCost)}";
        }
        else
        {
            rangeText.text = $"about {HudFormat.Distance(battery.Range)} left";
            chargerText.text = charging.CanDock ? "Land to charge" : $"Charger {HudFormat.Distance(charging.DistanceToNearest)}";
            chargerArrow.localRotation = HudFormat.Arrow(drone.transform, charging.Nearest.transform.position);
        }
        Warn();
    }
    #endregion

    #region custom methods
    private void Warn()
    {
        if (battery.IsLow && !warnedLow) { message.Show("Battery low. Fly to the yellow beam to charge", lowColor); }
        if (!battery.HasPower && !warnedEmpty) { message.Show("Battery empty. Landing, a tow is on its way", criticalColor); }
        warnedLow = battery.IsLow;
        warnedEmpty = !battery.HasPower;
    }

    private void ShowBill(float energy, int cost)
    {
        message.Show($"Charged {HudFormat.Energy(energy)}   {HudFormat.Money(-cost)}", fullColor);
    }

    private void ShowTow(ChargingStation station, int fee)
    {
        message.Show($"Towed to {station.DisplayName}   {HudFormat.Money(-fee)}", criticalColor);
    }
    #endregion
}
