using UnityEngine;

/// <summary>Steady wind with smooth random gusts.</summary>
public class Drone_Wind : MonoBehaviour
{
    #region Variables
    [Tooltip("Direction and speed in metres per second.")]
    [SerializeField] private Vector3 steadyWind = new Vector3(0.7f, 0f, 0.3f);
    [Tooltip("Largest gust in metres per second.")]
    [SerializeField] private float gustStrength = 1f;
    [Tooltip("How many times per second gusts change.")]
    [SerializeField] private float gustFrequency = 0.4f;

    public Vector3 Velocity
    {
        get
        {
            float t = Time.fixedTime * gustFrequency;
            Vector3 gust = new Vector3(Noise(t, 0f), 0.3f * Noise(t, 10f), Noise(t, 20f));
            return steadyWind + gust * gustStrength;
        }
    }
    #endregion

    #region custom methods
    public void SetWind(Vector3 steady, float gusts)
    {
        steadyWind = steady;
        gustStrength = gusts;
    }

    private static float Noise(float t, float row)
    {
        return Mathf.Clamp(Mathf.PerlinNoise(t, row + 0.5f) * 2f - 1f, -1f, 1f);
    }
    #endregion
}
