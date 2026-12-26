using UnityEngine;

/// <summary>One of the drone's four engines: lifts a quarter of the drone and spins its propeller.</summary>
[RequireComponent(typeof(BoxCollider))]
public class Drone_Engine : MonoBehaviour
{
    #region Variables
    [Header("Engine Properties")]
    [SerializeField] private float maxPower = 4f;

    [Header("Propeller Properties")]
    [SerializeField] private Transform propeller;
    [SerializeField] private float propRotationSpeed = 300f;
    #endregion

    #region custom methods
    public void UpdateEngine(Rigidbody rb, float throttle)
    {
        Vector3 engineForce = transform.up * ((rb.mass * Physics.gravity.magnitude) + (throttle * maxPower)) / 4f;
        rb.AddForce(engineForce, ForceMode.Force);
        HandlePropellers();
    }

    private void HandlePropellers()
    {
        if (!propeller) { return; }
        propeller.Rotate(Vector3.up * propRotationSpeed);
    }
    #endregion
}
