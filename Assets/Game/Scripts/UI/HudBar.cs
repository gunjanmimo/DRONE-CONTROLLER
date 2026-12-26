using UnityEngine;
using UnityEngine.UI;

/// <summary>A bar with rounded ends that fills from the left.</summary>
[RequireComponent(typeof(Image))]
public class HudBar : MonoBehaviour
{
    private Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    /// <param name="share">0 to 1.</param>
    public void Show(float share, Color color)
    {
        image.enabled = share > 0f;
        image.color = color;
        image.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(share), 1f);
    }
}
