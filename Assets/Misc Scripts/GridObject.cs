using UnityEngine;
using UnityEngine.InputSystem;

public class GridObject : MonoBehaviour
{
    private Grid gridManager;
    private GameObject heldObject;
    private Vector2 snappedPos;

    void Start()
    {
        GameObject gridManagerObject = GameObject.Find("Grid");
        gridManager = gridManagerObject.GetComponent<Grid>();
    }

    // If there's a heldObject the objects position is automatically snapped to the grid using SnapToGrid(Vector2 rawPosition).
    // If there's a heldObject and a mouse click, the heldObject is placed.
    void Update()
    {
        // While holding, move with mouse
        if (heldObject != null)
        {
            snappedPos = GetSnappedMousePosition();
            heldObject.transform.position = snappedPos;
        }

        // If object is placed
        if (heldObject != null && 
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            snappedPos = GetSnappedMousePosition();

            // Check if within grid bounds
            if (IsWithinGrid(snappedPos) && gridManager.CellIsEmpty(snappedPos))
            {
                PlaceTower();
            }
            else
            {
                // Out of bounds, destroy object
                Destroy(heldObject);
                heldObject = null;
            }
        }
    }

    // Takes in the prefab to place and initializes it as a held object.
    public void PickUpObject(GameObject prefabToDrag)
    {
        snappedPos = GetSnappedMousePosition();
        heldObject = Instantiate(prefabToDrag, snappedPos, Quaternion.identity);
    }

    private void PlaceTower()
    {
        ITower tower = heldObject.GetComponent<ITower>();
        if (tower != null)
        {
            tower.OnPlaced();
        }

        heldObject = null;
    }

    // Helper for converting a world position to a grid position.
    private Vector2 GetSnappedMousePosition()
    {
        if (Mouse.current == null)
            return Vector2.zero;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        return gridManager.SnapToGrid(worldPos);
    }

    // Ensures that the placement position is within the grid, if not deletes the object.
    private bool IsWithinGrid(Vector2 snappedPos)
    {
        return !(snappedPos.y < gridManager.offsetY * gridManager.cellSize ||
                 snappedPos.x < gridManager.offsetX * gridManager.cellSize ||
                 snappedPos.y > gridManager.offsetY + gridManager.height * gridManager.cellSize ||
                 snappedPos.x > gridManager.offsetX + gridManager.width * gridManager.cellSize);
    }
}