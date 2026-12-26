using UnityEngine;

/// <summary>Sets the drone's weight and runs its physics every physics step.</summary>
[RequireComponent(typeof(Rigidbody))]
public abstract class Drone_RigidBody : MonoBehaviour
{
    #region Variables
    [Header("Rigidbody Properties")]
    [SerializeField] private float weightInLbs = 1f;
    const float lbsToKg = 0.454f;

    protected Rigidbody rb;
    #endregion

    #region Main Methods
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = weightInLbs * lbsToKg;
    }

    private void FixedUpdate()
    {
        HandlePhysics();
    }
    #endregion

    #region custom methods
    protected abstract void HandlePhysics();
    #endregion
}
