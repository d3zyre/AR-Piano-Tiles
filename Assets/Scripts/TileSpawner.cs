using UnityEngine;
using System.Collections;

public class TileSpawner : MonoBehaviour
{
    public RectTransform canvasRect;    // Assign your Canvas RectTransform
    public GameObject tilePrefab;        // Your Tile prefab (UI Image)
    public int numberOfColumns = 8;
    public float tileWidth = 100f;
    public float tileHeight = 150f;

    public float fallSpeed = 200f;       // Tile fall speed (pixels/sec)
    public float spawnInterval = 1f;     // Time between spawns (seconds)

    void Start()
    {
        StartCoroutine(SpawnTilesRoutine());
    }

    IEnumerator SpawnTilesRoutine()
    {
        while (true)
        {
            SpawnTileAtRandomColumn();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnTileAtRandomColumn()
    {
        int colIndex = Random.Range(0, numberOfColumns);

        float canvasWidth = canvasRect.rect.width;
        float canvasHeight = canvasRect.rect.height;
        float columnWidth = canvasWidth / numberOfColumns;

        float xPos = (colIndex + 0.5f) * columnWidth - (canvasWidth / 2f);
        float yPos = (canvasHeight / 2f) + (tileHeight / 2f);  // Start just above screen top

        GameObject tile = Instantiate(tilePrefab, canvasRect);
        RectTransform tileRect = tile.GetComponent<RectTransform>();
        tileRect.localPosition = new Vector3(xPos, yPos, 0);
        tileRect.sizeDelta = new Vector2(tileWidth, tileHeight);

        // Add the TileMovement component and set fall speed
        TileMovement moveScript = tile.AddComponent<TileMovement>();
        moveScript.fallSpeed = fallSpeed;
    }
}
