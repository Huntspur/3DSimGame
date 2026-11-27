using UnityEngine;
using UnityEngine.Rendering;

public class PlacementState : IBuildingState
{
    private int selectedObjectIndex = -1;
    int ID;
    Grid grid;
    PreviewSystem previewSystem;
    ObjectsDatabaseSO database;
    GridData floorData, furnitureData;
    ObjectPlacer objectPlacer;
    private LayerMask wallLayer;
    private float wallCheckHalfHeight = 1f;
    private float wallCheckPadding = 0.05f;

    public PlacementState(int iD, Grid grid, PreviewSystem previewSystem, ObjectsDatabaseSO database, GridData floorData, GridData furnitureData, ObjectPlacer objectPlacer, LayerMask wallLayer, float wallCheckHalfHeight, float wallCheckPadding)
    {
        ID = iD;
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.database = database;
        this.floorData = floorData;
        this.furnitureData = furnitureData;
        this.objectPlacer = objectPlacer;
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


        bool placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex); //check if the object can be placed at the specified position in the grid based on its size and the positions that are already occupied by other objects
        if (!placementValidity)
        {
            return;
        }

        int index = objectPlacer.PlaceObject(database.objectsData[selectedObjectIndex].prefab, grid.CellToWorld(gridPosition));

        GridData selectedData = database.objectsData[selectedObjectIndex].ID == 0 ? furnitureData : furnitureData;
        selectedData.AddObjectAt(gridPosition, database.objectsData[selectedObjectIndex].Size, database.objectsData[selectedObjectIndex].ID, index);

        previewSystem.UpdatePreviewPosition(grid.CellToWorld(gridPosition), false);
    }

    private bool CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex)
    {
        Vector2Int size = database.objectsData[selectedObjectIndex].Size;

        if (IsOverlappingWall(gridPosition, size))
        {
            return false;
        }

        GridData selectedData = database.objectsData[selectedObjectIndex].ID == 0 ? furnitureData : furnitureData;
        return selectedData.CanPlaceObjectAt(gridPosition, size);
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

    public void UpdateState(Vector3Int gridPosition)
    {
        bool placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex);
        previewSystem.UpdatePreviewPosition(grid.CellToWorld(gridPosition), placementValidity);
    }
}
