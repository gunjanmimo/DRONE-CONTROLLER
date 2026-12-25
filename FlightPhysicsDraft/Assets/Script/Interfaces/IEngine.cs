using UnityEngine;

public interface IEngine
{
    /// <summary>Prepares the motor, already spinning at the given thrust in newtons.</summary>
    void InitEngine(Rigidbody rb, float initialThrust);
    /// <summary>Applies one physics step of thrust and reaction torque.</summary>
    /// <param name="commandedThrust">Requested thrust in newtons.</param>
    /// <param name="thrustScale">Share of full thrust the battery can still deliver, 0 to 1.</param>
    void UpdateEngine(Rigidbody rb, float commandedThrust, float thrustScale);
}
