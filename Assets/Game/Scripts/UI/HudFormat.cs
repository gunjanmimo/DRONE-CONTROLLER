using System.Globalization;
using UnityEngine;

/// <summary>How numbers are written on screen.</summary>
public static class HudFormat
{
    public static string Money(int cents)
    {
        string amount = "€" + (Mathf.Abs(cents) / 100m).ToString("N2", CultureInfo.InvariantCulture);
        return cents < 0 ? "-" + amount : amount;
    }

    /// <summary>Minutes and seconds, with a minus sign when negative.</summary>
    public static string Clock(float time)
    {
        int seconds = Mathf.CeilToInt(time);
        string sign = seconds < 0 ? "-" : "";
        seconds = Mathf.Abs(seconds);
        return $"{sign}{seconds / 60}:{seconds % 60:00}";
    }

    public static string Energy(float kwh)
    {
        return kwh.ToString("0.00", CultureInfo.InvariantCulture) + " kWh";
    }

    public static string Distance(float metres)
    {
        return metres < 1000f ? $"{metres:0} m" : (metres / 1000f).ToString("0.0", CultureInfo.InvariantCulture) + " km";
    }

    /// <summary>Rotation for an arrow on screen. Up means straight ahead of the drone.</summary>
    public static Quaternion Arrow(Transform drone, Vector3 target)
    {
        Vector3 toTarget = target - drone.position;
        float bearing = Mathf.Atan2(toTarget.x, toTarget.z) * Mathf.Rad2Deg;
        return Quaternion.Euler(0f, 0f, drone.eulerAngles.y - bearing);
    }
}
