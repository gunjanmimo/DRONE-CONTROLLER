using UnityEngine;

/// <summary>Small on-screen readout of flight state.</summary>
[RequireComponent(typeof(Drone_Controller))]
public class Drone_Hud : MonoBehaviour
{
    private Drone_Controller drone;
    private Drone_Battery battery;

    private void Awake()
    {
        drone = GetComponent<Drone_Controller>();
        battery = GetComponent<Drone_Battery>();
    }

    private void OnGUI()
    {
        string text = $"Height  {transform.position.y - drone.StartHeight:0.0} m\n"
                    + $"Speed   {drone.Velocity.magnitude:0.0} m/s\n"
                    + $"Climb   {drone.Velocity.y:0.0} m/s";
        if (battery)
        {
            string state = battery.IsEmpty ? "  EMPTY" : battery.IsLow ? "  LOW: LANDING" : "";
            text += $"\nBattery {battery.Charge:P0}  {battery.Voltage:0.0} V{state}";
        }
        GUI.Box(new Rect(10, 10, 230, 76), GUIContent.none);
        GUI.Label(new Rect(20, 14, 215, 70), text);
    }
}
