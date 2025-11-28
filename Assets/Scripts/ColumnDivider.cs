using UnityEngine;
using UnityEngine.UI;

public class ColumnDividerCreator : MonoBehaviour
{
    public RectTransform canvasRect;         // Your Canvas RectTransform
    public GameObject dividerPrefab;          // UI Image prefab for a thin vertical line
    public int numberOfColumns = 8;            // Number of columns in your grid

    public float dividerWidth = 2f;            // Thickness of the line
    public Color dividerColor = new Color(1f, 1f, 1f, 0.3f); // Semi-transparent white

    void Start()
    {
        CreateDividers();
    }

    void CreateDividers()
    {
        float columnWidth = canvasRect.rect.width / numberOfColumns;

        for (int i = 1; i < numberOfColumns; i++)
        {
            // Instantiate a divider line
            GameObject divider = Instantiate(dividerPrefab, canvasRect);
            RectTransform dividerRect = divider.GetComponent<RectTransform>();

            // Set size: thin vertical line extending full height of canvas
            dividerRect.sizeDelta = new Vector2(dividerWidth, canvasRect.rect.height);

            // Position: X at column boundary, Y centered
            float posX = (columnWidth * i) - (canvasRect.rect.width / 2f);
            dividerRect.localPosition = new Vector3(posX, 0, 0);

            // Set color
            Image img = divider.GetComponent<Image>();
            if (img != null)
            {
                img.color = dividerColor;
            }
        }
    }
}
