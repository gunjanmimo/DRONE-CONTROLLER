using UnityEngine;

/// <summary>Pilot commands, each axis from -1 to 1. Implement this to fly the drone from code.</summary>
public interface IDroneInput
{
    /// <summary>x = roll right, y = pitch forward.</summary>
    Vector2 Cyclic { get; }
    /// <summary>Turn right.</summary>
    float Pedals { get; }
    /// <summary>Climb. Zero holds the current height.</summary>
    float Throttle { get; }
}
