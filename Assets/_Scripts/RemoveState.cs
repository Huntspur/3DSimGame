using System;
using UnityEngine;

public class RemoveState : IBuildingState
{
    private int selectedObjectIndex = -1;
    Grid grid;
    PreviewSystem previewSystem;
    GridData floorData, furnitureData;
    ObjectPlacer objectPlacer;
    private LayerMask wallLayer;
    private float wallCheckHalfHeight = 1f;
    private float wallCheckPadding = 0.05f;
    private EconomyManager economyManager;

    public RemoveState(Grid grid, PreviewSystem previewSystem, GridData floorData, GridData furnitureData, ObjectPlacer objectPlacer, EconomyManager economyManager, LayerMask wallLayer, float wallCheckHalfHeight, float wallCheckPadding)
    {
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.floorData = floorData;
        this.furnitureData = furnitureData;
        this.economyManager = economyManager;
        this.objectPlacer = objectPlacer;
        this.wallLayer = wallLayer;
        this.wallCheckHalfHeight = wallCheckHalfHeight;
        this.wallCheckPadding = wallCheckPadding;

        previewSystem.StartShowingRemovePreview();
    }

    public void EndState()
    {
        previewSystem.StopShowingPreview();
    }

    public void OnAction(Vector3Int gridPosition)
    {
        GridData selectedData = null;
        if (furnitureData.CanPlaceObjectAt(gridPosition, Vector2Int.one) == false)
        {
            selectedData = furnitureData;
        }
        else if (floorData.CanPlaceObjectAt(gridPosition, Vector2Int.one) == false)
        {
            selectedData = floorData;
        }
        if (selectedData == null)
        {
            // Handle the case where no valid data is found
            //sound effect or visual feedback to indicate that there is nothing to remove
        }
        else 
        {
            selectedObjectIndex = selectedData.GetRepresentationIndex(gridPosition);
            if(selectedObjectIndex == -1)
            {
                // Handle the case where the position is not occupied by any object
                return;
            }
            selectedData.RemoveObjectAt(gridPosition);
            ObjectData removedData = objectPlacer.RemoveObjectAt(selectedObjectIndex);
            if (removedData != null)
            {
                economyManager.Refund(removedData);
            }
        }
        Vector3 cellPosition = grid.CellToWorld(gridPosition);
        previewSystem.UpdatePreviewPosition(cellPosition, checkIfSelectionIsValid(gridPosition)); // Update the preview position to the cell position
    
    }

    private bool checkIfSelectionIsValid(Vector3Int gridPosition)
    {
        return !(furnitureData.CanPlaceObjectAt(gridPosition, Vector2Int.one) && floorData.CanPlaceObjectAt(gridPosition, Vector2Int.one));
    }

    public PlacementResult UpdateState(Vector3Int gridPosition)
    {
        bool validity = checkIfSelectionIsValid(gridPosition);
        
        previewSystem.UpdatePreviewPosition(grid.CellToWorld(gridPosition), validity);
        return PlacementResult.Valid;
    }
    public void Rotate() { }
}
