using UnityEngine;
using UnityEngine.UI;

public class CameraFeedController : MonoBehaviour
{
    public RawImage rawImage;          // Reference to the UI RawImage where webcam feed is shown
    private WebCamTexture webcamTexture;

    void Start()
    {
        // Initialize webcam texture
        webcamTexture = new WebCamTexture();

        // Assign webcam texture to RawImage's texture and material
        rawImage.texture = webcamTexture;
        rawImage.material.mainTexture = webcamTexture;

        // Play the camera feed
        webcamTexture.Play();

        // Flip horizontally to get non-mirrored feed
        rawImage.rectTransform.localScale = new Vector3(-1, 1, 1);
    }

    void OnDisable()
    {
        // Stop the webcam when the script or scene is disabled/stopped
        if (webcamTexture != null)
        {
            webcamTexture.Stop();
        }
    }
}
