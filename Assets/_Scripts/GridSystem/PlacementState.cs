using UnityEngine;

public enum PlacementResult 
{
    Valid,
    Power,
    Money,
    Wall,
    Occupied    
}

public class PlacementState : IBuildingState
{
    private int selectedObjectIndex = -1;
    int ID;
    int rotationY = 0;
    Grid grid;
    PreviewSystem previewSystem;
    ObjectsDatabaseSO database;
    GridData floorData, furnitureData;
    ObjectPlacer objectPlacer;
    private LayerMask wallLayer;
    private float wallCheckHalfHeight = 1f;
    private float wallCheckPadding = 0.05f;

    private EconomyManager economyManager;


    public PlacementState(int iD, Grid grid, PreviewSystem previewSystem, ObjectsDatabaseSO database, GridData floorData, GridData furnitureData, ObjectPlacer objectPlacer, EconomyManager economyManager, LayerMask wallLayer, float wallCheckHalfHeight, float wallCheckPadding)
    {
        ID = iD;
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.database = database;
        this.floorData = floorData;
        this.furnitureData = furnitureData;
        this.objectPlacer = objectPlacer;
        this.economyManager = economyManager;
        this.wallLayer = wallLayer;
        this.wallCheckHalfHeight = wallCheckHalfHeight;
        this.wallCheckPadding = wallCheckPadding;

        selectedObjectIndex = database.objectsData.FindIndex(data => data.ID == ID);//find the index of the object in the database based on its ID. This is used to identify which object the player wants to place in the grid.
        if (selectedObjectIndex > -1)
        {
            //enable the grid visualisation and cell indicator, allowing the player to see where they can place the object
            previewSystem.StartShowingPlacementPreview(database.objectsData[selectedObjectIndex].prefab, database.objectsData[selectedObjectIndex].Size);
        }
        else
        {
            throw new System.Exception("No id found");
        }
    }

    public void EndState()
    {
        previewSystem.StopShowingPreview();
    }

    public void OnAction(Vector3Int gridPosition)
    {
        if (CheckPlacementValidity(gridPosition, selectedObjectIndex) != PlacementResult.Valid)
        { 
            return; 
        }

        ObjectData data = database.objectsData[selectedObjectIndex];
        if (!economyManager.AttemptPurchase(data))
        { 
            return; 
        }

        Vector3 cellPosition = grid.CellToWorld(gridPosition);
        GetFootprint(cellPosition, out Vector3 pivot, out Vector2 footprintSize);

        int index = objectPlacer.PlaceObject(data, pivot, footprintSize, rotationY);

        furnitureData.AddObjectAt(gridPosition, GetRotatedSize(), data.ID, index);
        previewSystem.UpdatePreviewPosition(cellPosition, false, pivot, footprintSize, rotationY);
    }

    private PlacementResult CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex)
    {
        ObjectData data = database.objectsData[selectedObjectIndex];

        if (!economyManager.CanPlace(data))
        {
            if(economyManager.Money < data.Cost)
            {
                return PlacementResult.Money;
            }
            return PlacementResult.Power;
        }

        Vector2Int size = GetRotatedSize();

        if (IsOverlappingWall(gridPosition, size))
        {
            return PlacementResult.Wall;
        }
        if (!furnitureData.CanPlaceObjectAt(gridPosition, size))
        {
            return PlacementResult.Occupied;
        }
        return PlacementResult.Valid;
    }
    private bool IsOverlappingWall(Vector3Int gridPosition, Vector2Int size)
    {
        Vector3 cellSize = grid.cellSize;
        Vector3 origin = grid.CellToWorld(gridPosition);

        float halfX = size.x * cellSize.x * 0.5f;
        float halfZ = size.y * cellSize.z * 0.5f;

        Vector3 center = origin + new Vector3(halfX, wallCheckHalfHeight, halfZ);
        Vector3 halfExtents = new Vector3(halfX - wallCheckPadding, wallCheckHalfHeight, halfZ - wallCheckPadding);

        return Physics.CheckBox(center, halfExtents, Quaternion.identity, wallLayer);
    }

    public PlacementResult UpdateState(Vector3Int gridPosition)
    {
        PlacementResult result = CheckPlacementValidity(gridPosition, selectedObjectIndex);

        Vector3 cellPosition = grid.CellToWorld(gridPosition);
        GetFootprint(cellPosition, out Vector3 pivot, out Vector2 footprintSize);

        previewSystem.UpdatePreviewPosition(cellPosition, result == PlacementResult.Valid, pivot, footprintSize, rotationY);
        return result;
    }

    public void Rotate()
    {
        rotationY = (rotationY + 90) % 360;
        previewSystem.UpdateCellIndicatorSize(GetRotatedSize());
    }

    private Vector2Int GetRotatedSize()
    {
        Vector2Int size = database.objectsData[selectedObjectIndex].Size;
        return (rotationY == 90 || rotationY == 270) ? new Vector2Int(size.y, size.x) : size;
    }

    private void GetFootprint(Vector3 cellPosition, out Vector3 pivot, out Vector2 footprintSize)
    {
        Vector2Int size = database.objectsData[selectedObjectIndex].Size;   // unrotated
        Vector2Int rotated = GetRotatedSize();

        footprintSize = new Vector2(size.x * grid.cellSize.x, size.y * grid.cellSize.z);
        pivot = cellPosition + new Vector3(rotated.x * grid.cellSize.x * 0.5f, 0f, rotated.y * grid.cellSize.z * 0.5f);
    }
}
