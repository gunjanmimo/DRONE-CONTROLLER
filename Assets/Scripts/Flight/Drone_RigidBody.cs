using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class Drone_RigidBody : MonoBehaviour
{


    #region Variables
    [Header("Rigidbody Properties")]
    [SerializeField] private float weightInLbs = 1f;
    const float lbsToKg = 0.454f;

    protected Rigidbody rb;
    protected float startDrag;
    protected float startAngularDrag;
    #endregion

    #region Main Methods
    // Start is called before the first frame update
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb)
        {
            rb.mass = weightInLbs * lbsToKg;
            startDrag = rb.linearDamping;
            startAngularDrag = rb.angularDamping;
        }
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (!rb)
        {
            return;
        }
        HandlePhysics();
    }


    #endregion

    #region custom methods
    protected virtual void HandlePhysics()
    {
    }
    #endregion
}
