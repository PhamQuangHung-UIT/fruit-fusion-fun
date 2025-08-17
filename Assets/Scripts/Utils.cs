using UnityEditor;
using UnityEngine;

public class Utils
{

    public static int NormalRandomClamped(int min, int max)
    {
        return Mathf.RoundToInt(NormalRandomClamped(min, (float) max));
    }

    // Generate a normal random number with clamping between min and max
    public static float NormalRandomClamped(float min, float max)
    {
        // Calculate the mean as the average of min and max
        float mean = (min + max) / 2f;
        // Estimate a standard deviation to cover most of the range (68% within 1 std dev)
        float stdDev = (max - min) / 6f;

        float u1 = Random.value;
        float u2 = Random.value;

        // Box-Muller transform
        float z0 = Mathf.Sqrt(-2.0f * Mathf.Log(u1)) * Mathf.Cos(2.0f * Mathf.PI * u2);

        // Adjust to the desired mean and standard deviation
        float result = mean + z0 * stdDev;

        // Clamp the value between min and max
        return Mathf.Clamp(result, min, max);
    }

    public static Vector2 MousePosition
    {
        get
        {
            if (Application.isMobilePlatform)
            {
                if (Input.touchCount == 0)
                    return new(float.PositiveInfinity, float.PositiveInfinity);
                return Input.GetTouch(0).position;
            }
            else
            {
                return Input.mousePosition;
            }
        }
    }
}
