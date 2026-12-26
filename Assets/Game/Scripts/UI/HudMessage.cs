using UnityEngine;
using UnityEngine.UI;

/// <summary>A message that pops up in the middle of the screen and goes away by itself.</summary>
public class HudMessage : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Text text;

    const float seconds = 4f;
    private float hideAt;

    public void Show(string message, Color color)
    {
        text.text = message;
        text.color = color;
        hideAt = Time.time + seconds;
        panel.SetActive(true);
    }

    private void Update()
    {
        if (Time.time >= hideAt) { panel.SetActive(false); }
    }
}
