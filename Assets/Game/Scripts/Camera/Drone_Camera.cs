using UnityEngine;

/// <summary>
/// Follows the drone's position and heading but not its pitch or roll, so the drone visibly leans on screen.
/// Drone_Controller adds this to any camera attached to the drone.
/// </summary>
public class Drone_Camera : MonoBehaviour
{
    #region Variables
    private Transform drone;
    private Vector3 offset;
    private Quaternion startRotation;
    #endregion

    #region Main Methods
    private void LateUpdate()
    {
        Quaternion heading = Heading();
        transform.SetPositionAndRotation(drone.position + heading * offset, heading * startRotation);
    }
    #endregion

    #region custom methods
    /// <summary>Keeps the camera's current view of the drone.</summary>
    public void Follow(Transform target)
    {
        drone = target;
        Quaternion toLocal = Quaternion.Inverse(Heading());
        offset = toLocal * (transform.position - drone.position);
        startRotation = toLocal * transform.rotation;
    }

    private Quaternion Heading()
    {
        return Quaternion.Euler(0f, drone.eulerAngles.y, 0f);
    }
    #endregion
}
