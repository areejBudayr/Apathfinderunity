using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    public GameObject cellPrefab;
    public int width = 10;
    public int height = 10;
    public float spacing = 1.1f;

    public Cell[,] grid;

    public Cell startCell;
    public Cell endCell;

    void Start()
    {
        grid = new Cell[width, height];

        float offsetX = -(width - 1) * spacing / 2f;
        float offsetY = -(height - 1) * spacing / 2f;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = new Vector3(
                    x * spacing + offsetX,
                    y * spacing + offsetY,
                    0
                );

                GameObject cellObj = Instantiate(cellPrefab, pos, Quaternion.identity);

                Cell c = cellObj.GetComponent<Cell>();
                if (c == null)
                {
                    Debug.LogError("Le prefab Cell n’a PAS de script Cell !");
                    continue;
                }

                c.x = x;
                c.y = y;

                grid[x, y] = c;
            }
        }

        // Start & End
        startCell = grid[0, 0];
        endCell = grid[width - 1, height - 1];

        startCell.SetAsStart();
        endCell.SetAsEnd();
    }
}
