using UnityEngine;
using UnityEngine.UI;

public class TapDetector : MonoBehaviour
{
    public RectTransform markerDot;  // Assign the UI Image RectTransform of the marker dot
    public float tapRadius = 50f;    // Max distance to consider as a tap

    void Update()
    {
        if (markerDot == null) return;

        Vector2 tapPos = markerDot.position;  // Screen space position of the marker

        foreach (GameObject tileObj in GameObject.FindGameObjectsWithTag("Tile"))
        {
            RectTransform tileRect = tileObj.GetComponent<RectTransform>();
            if (tileRect != null)
            {
                // Check if marker dot position overlaps tile Rect (using RectTransformUtility)
                if (RectTransformUtility.RectangleContainsScreenPoint(tileRect, tapPos))
                {
                    // Tap detected on tile
                    Debug.Log("Tile tapped!");
                    Destroy(tileObj);
                    // Add scoring logic here
                    break;  // Assumes single tap only hits one tile per frame
                }
            }
        }
    }
}
