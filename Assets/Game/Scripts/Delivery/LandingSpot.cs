using UnityEngine;

public enum LandingState { Away, TooHigh, TooFast, Ready }

/// <summary>A stand the drone can land on. Its position is the middle of the landing deck.</summary>
public class LandingSpot : MonoBehaviour
{
    #region Variables
    [SerializeField] private string displayName;
    [Tooltip("Metres. The drone must be inside this circle.")]
    [SerializeField] private float radius = 1.6f;

    const float maxHeight = 0.5f;
    const float maxSpeed = 1.5f;

    public string DisplayName { get => displayName; }
    public float Radius { get => radius; }
    #endregion

    #region custom methods
    /// <summary>Distance along the ground, ignoring height.</summary>
    public float DistanceFrom(Vector3 point)
    {
        Vector3 offset = point - transform.position;
        offset.y = 0f;
        return offset.magnitude;
    }

    /// <summary>Whether the drone is low and slow enough over the deck, and if not, what is wrong.</summary>
    public LandingState Check(Rigidbody drone)
    {
        if (DistanceFrom(drone.position) > radius) { return LandingState.Away; }
        if (drone.position.y - transform.position.y > maxHeight) { return LandingState.TooHigh; }
        return drone.linearVelocity.magnitude > maxSpeed ? LandingState.TooFast : LandingState.Ready;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
    #endregion
}
