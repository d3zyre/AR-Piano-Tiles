using UnityEngine;
using UnityEngine.UI;

public class ColorMarkerTrackerWithDot : MonoBehaviour
{
    public RawImage rawImage;            // Webcam feed UI element
    public Image markerDot;              // UI Image for marker dot to visualize position
    public Color targetColor = Color.red;
    public float colorTolerance = 0.2f;

    private WebCamTexture webcamTexture;

    void Start()
    {
        if (markerDot != null)
            markerDot.enabled = false;  // Hide marker dot initially

        webcamTexture = new WebCamTexture();
        rawImage.texture = webcamTexture;
        webcamTexture.Play();
    }

    void Update()
    {
        if (webcamTexture.didUpdateThisFrame)
        {
            Vector2? markerPos = GetMarkerPosition();
            if (markerPos.HasValue)
            {
                if (markerDot != null)
                {
                    markerDot.enabled = true;

                    // Flip marker's horizontal position to fix mirroring
                    float flippedX = 1f - markerPos.Value.x;

                    Vector2 screenPos = new Vector2(
                        flippedX * Screen.width,
                        markerPos.Value.y * Screen.height);

                    // Move the dot to this position
                    markerDot.rectTransform.position = screenPos;
                }
            }
            else
            {
                if (markerDot != null)
                    markerDot.enabled = false;
            }
        }
    }

    Vector2? GetMarkerPosition()
    {
        Color32[] pixels = webcamTexture.GetPixels32();
        int count = 0;
        float sumX = 0, sumY = 0;

        for (int i = 0; i < pixels.Length; i++)
        {
            if (IsColorMatch(pixels[i], targetColor, colorTolerance))
            {
                int x = i % webcamTexture.width;
                int y = i / webcamTexture.width;
                sumX += x;
                sumY += y;
                count++;
            }
        }

        if (count > 0)
        {
            return new Vector2(sumX / count / webcamTexture.width, sumY / count / webcamTexture.height);
        }
        return null;
    }

    bool IsColorMatch(Color32 pixelColor, Color target, float tolerance)
    {
        float r = pixelColor.r / 255f;
        float g = pixelColor.g / 255f;
        float b = pixelColor.b / 255f;

        float diffR = Mathf.Abs(r - target.r);
        float diffG = Mathf.Abs(g - target.g);
        float diffB = Mathf.Abs(b - target.b);

        return (diffR + diffG + diffB) / 3f < tolerance;
    }
}
