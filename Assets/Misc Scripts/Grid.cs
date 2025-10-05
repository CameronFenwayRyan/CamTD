using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;


public class Grid : MonoBehaviour
{
    public int width = 17;   // number of columns
    public int height = 10;   // number of rows
    public float cellSize = 1f; // size of each cell
    public float offsetX = -5.5f; // grid offset in X direction (can be negative)
    public float offsetY = -5; // grid offset in Y direction (can be negative)
    public Color gridColor = Color.green;
    private float xAfterOffset = -5.5f;
    private float yAfterOffset = -5;
    private int[,] gridArray;


    [SerializeField] private float lineWidth = 0.05f;


    // Initiates offsets and grid size and calls DrawGrid().
    void Start()
    {
        xAfterOffset = 0 + offsetX;
        yAfterOffset = 0 + offsetY;
        gridArray = new int[width, height];
        DrawGrid();
    }


    // Returns Vector2(x, y) coords that snap to the grid.
    public Vector2 SnapToGrid(Vector2 rawPosition)
    {
        float x = Mathf.Round(rawPosition.x / cellSize) * cellSize;
        float y = Mathf.Floor(rawPosition.y / cellSize) * cellSize + 0.5f; // adjust for center of cell
        return new Vector2(x, y);
    }

    // Uses virtual mapped array to check whether or not the cell to be placed is empty
    public bool CellIsEmpty(Vector2 snappedPos)
    {
        int gridX = Mathf.FloorToInt((snappedPos.x - offsetX) / cellSize);
        int gridY = Mathf.FloorToInt((snappedPos.y - offsetY) / cellSize);
        // Check if occupied
        if (gridArray[gridX, gridY] == 1)
        {
            return false;
        }
        else
        {
            gridArray[gridX, gridY] = 1;
            return true;
        }
    }


    // Draws the grid with the desired offset, cell size, height and width dimensions.
    void DrawGrid()
    {
        // Vertical lines
        for (float x = xAfterOffset; x <= width + offsetX; x++)
        {
            Vector3 start = new Vector3(x * cellSize, yAfterOffset * cellSize, 0);
            Vector3 end = new Vector3(x * cellSize, (yAfterOffset + height) * cellSize, 0);
            MakeLine(start, end);
        }


        // Horizontal lines
        for (float y = yAfterOffset; y <= height + offsetY; y++)
        {
            Vector3 start = new Vector3(xAfterOffset * cellSize, y * cellSize, 0);
            Vector3 end = new Vector3((xAfterOffset + width) * cellSize, y * cellSize, 0);
            MakeLine(start, end);
        }
    }


    // Used by draw grid to draw lines.
    void MakeLine(Vector3 start, Vector3 end)
    {
        GameObject lineObj = new GameObject("GridLine");
        lineObj.transform.parent = transform;
        var lr = lineObj.AddComponent<LineRenderer>();


        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);


        lr.startWidth = lr.endWidth = lineWidth;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lr.endColor = gridColor;
        lr.sortingOrder = 1; // makes sure grid is behind other sprites
    }
}
