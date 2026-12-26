using UnityEngine;

/// <summary>Coloured beam and ground circle that show where to fly next.</summary>
public class DeliveryMarker : MonoBehaviour
{
    #region Variables
    [SerializeField] private Renderer beam;
    [SerializeField] private Renderer zone;
    #endregion

    #region custom methods
    public void Show(LandingSpot location, Color color)
    {
        gameObject.SetActive(true);
        transform.position = location.transform.position;
        zone.transform.localScale = new Vector3(location.Radius * 2f, zone.transform.localScale.y, location.Radius * 2f);
        beam.material.color = new Color(color.r, color.g, color.b, 0.3f);
        zone.material.color = new Color(color.r, color.g, color.b, 0.5f);
    }

    /// <summary>The beam is only in the way once the drone is inside it.</summary>
    public void ShowBeam(bool visible)
    {
        beam.enabled = visible;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
    #endregion
}
