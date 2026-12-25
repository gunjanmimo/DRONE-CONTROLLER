using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Drone_RigidBody : MonoBehaviour
{
    #region Variables
    [Header("Rigidbody Properties")]
    [SerializeField] private float weightInLbs = 2.5f;
    const float lbsToKg = 0.454f;

    protected Rigidbody rb;
    #endregion

    #region Main Methods
    protected virtual void Awake()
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
    protected virtual void HandlePhysics()
    {
    }
    #endregion
}
