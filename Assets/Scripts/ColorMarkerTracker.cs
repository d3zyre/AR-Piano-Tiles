using UnityEngine;
using UnityEngine.UI;

public class ColorMarkerTracker : MonoBehaviour
{
    public RawImage rawImage;          // Webcam feed UI display
    public Color targetColor = Color.red;  // Marker color to detect (set in Inspector)
    public float colorTolerance = 0.2f;    // How much color difference is allowed

    private WebCamTexture webcamTexture;
    private Texture2D texture2D;

    void Start()
    {
        webcamTexture = new WebCamTexture();
        rawImage.texture = webcamTexture;
        webcamTexture.Play();
        texture2D = new Texture2D(webcamTexture.width, webcamTexture.height);
    }

    void Update()
    {
        if (webcamTexture.didUpdateThisFrame)
        {
            ProcessFrame();
        }
    }

    void ProcessFrame()
    {
        // Get current webcam pixels
        Color32[] pixels = webcamTexture.GetPixels32();

        int count = 0;
        float avgX = 0f, avgY = 0f;

        for (int i = 0; i < pixels.Length; i++)
        {
            if (IsColorMatch(pixels[i], targetColor, colorTolerance))
            {
                int x = i % webcamTexture.width;
                int y = i / webcamTexture.width;

                avgX += x;
                avgY += y;
                count++;
            }
        }

        if (count > 0)
        {
            avgX /= count;
            avgY /= count;

            // Convert to normalized viewport coordinates
            float normX = avgX / webcamTexture.width;
            float normY = avgY / webcamTexture.height;

            Debug.Log("Marker detected at normalized position: " + normX + ", " + normY);
            // TODO: Use this position for gameplay (e.g., tapping tiles)
        }
    }

    bool IsColorMatch(Color32 pixelColor, Color target, float tolerance)
    {
        float diffR = Mathf.Abs(pixelColor.r / 255f - target.r);
        float diffG = Mathf.Abs(pixelColor.g / 255f - target.g);
        float diffB = Mathf.Abs(pixelColor.b / 255f - target.b);

        return (diffR + diffG + diffB) / 3f < tolerance;
    }
}
