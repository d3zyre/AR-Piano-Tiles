using UnityEngine;

public class TileMovement : MonoBehaviour
{
    public float fallSpeed = 200f; // Speed in pixels per second

    RectTransform rt;

    void Start()
    {
        rt = GetComponent<RectTransform>();
    }

    void Update()
    {
        float moveAmount = fallSpeed * Time.deltaTime;

        // Move the tile downward by reducing the localPosition.y
        rt.localPosition -= new Vector3(0, moveAmount, 0);

        // Optional: Destroy tile if it moves too far below the screen (e.g., -canvas height)
        if (rt.localPosition.y < -500) // Adjust this threshold based on your Canvas height
        {
            Destroy(gameObject);
            // You can also trigger miss logic here if needed
        }
    }
}
