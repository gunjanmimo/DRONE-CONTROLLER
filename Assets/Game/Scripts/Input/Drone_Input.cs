using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Reads the stick, turn and throttle keys for the flight scripts.</summary>
[RequireComponent(typeof(PlayerInput))]
public class Drone_Input : MonoBehaviour
{
    #region Variables
    private Vector2 cyclic;
    private float pedals;
    private float throttle;

    public Vector2 Cyclic { get => cyclic; }
    public float Pedals { get => pedals; }
    public float Throttle { get => throttle; }

    #endregion

    #region Input Methods
    private void OnCyclic(InputValue value)
    {
        cyclic = value.Get<Vector2>();
    }
    private void OnPedals(InputValue value)
    {
        pedals = value.Get<float>();
    }
    private void OnThrottle(InputValue value)
    {
        throttle = value.Get<float>();
    }
    #endregion
}
