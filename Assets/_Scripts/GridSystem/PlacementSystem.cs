using System;
using UnityEngine;
using System.Collections.Generic;
public class PlacementSystem : MonoBehaviour
{

    [SerializeField]
    private InputManager inputManager;

    [SerializeField]
    private Grid grid;

    [SerializeField]
    private ObjectsDatabaseSO data;

    [SerializeField]
    private GameObject gridVisualisation;

    private GridData floorData, furnitureData;

    [SerializeField]
    private PreviewSystem previewSystem;

    [SerializeField]
    private ObjectPlacer objectPlacer;

    [SerializeField] 
    private EconomyManager economy;

    IBuildingState buildingState;//the current state of the placement system, which can be either a placement state or a default state. The buildingState variable is used to determine how the system should behave when the player interacts with the grid, such as placing an object or canceling the placement. It is set to null when no object is being placed, and it is updated when the player starts or stops placing an object.
    private Vector3Int lastDetectedPosition = Vector3Int.zero;


    [SerializeField] private LayerMask wallLayer;          
    [SerializeField] private float wallCheckHalfHeight = 1f; 
    [SerializeField] private float wallCheckPadding = 0.05f; 


    public event Action<PlacementResult> OnPlacementResult;

   
    private void Start()
    {
        StopPlacement();
        floorData = new();
        furnitureData = new();
    }

    public void StartPlacement(int objectIndex) //called when the player clicks on a button to place an object in the grid. The objectIndex parameter is used to identify which object the player wants to place. This method sets up the necessary variables and enables the grid visualisation and cell indicator, allowing the player to see where they can place the object. It also subscribes to the OnClicked and OnExit events of the inputManager, so that when the player clicks or exits the placement mode, the appropriate methods are called.
    {
        StopPlacement();//stop any previous placement before starting a new one
        gridVisualisation.SetActive(true);
        buildingState = new PlacementState(objectIndex, grid, previewSystem, data, floorData, furnitureData, objectPlacer, economy, wallLayer, wallCheckHalfHeight, wallCheckPadding); inputManager.OnClicked += PlaceStructure;
        inputManager.OnExit += StopPlacement;
    }

    public void StartRemoving() 
    {
        StopPlacement();
        gridVisualisation.SetActive(true);
        buildingState = new RemoveState(grid, previewSystem, floorData, furnitureData, objectPlacer, economy, wallLayer, wallCheckHalfHeight, wallCheckPadding); inputManager.OnClicked += PlaceStructure;
        inputManager.OnExit += StopPlacement;
    }
    public void StopPlacement() //called when the player exits the placement mode or clicks on a button to stop placing an object. This method resets the selectedObjectIndex to -1, disables the grid visualisation and cell indicator, and unsubscribes from the OnClicked and OnExit events of the inputManager, so that the appropriate methods are no longer called.
    {
        if(buildingState == null)
        {
            return;
        }
        gridVisualisation.SetActive(false);
        buildingState.EndState();
        inputManager.OnClicked -= PlaceStructure;
        inputManager.OnExit -= StopPlacement;
        lastDetectedPosition = Vector3Int.zero;
        OnPlacementResult?.Invoke(PlacementResult.Valid);
        buildingState = null;
    }

    private void PlaceStructure()//called when the player clicks on the grid to place an object. This method checks if the player is currently placing an object and if the mouse pointer is not over a UI element. If both conditions are met, it gets the mouse position and converts it to a grid position using the WorldToCell method of the grid. It then instantiates a new object based on the selectedObjectIndex and sets its position to the grid position using the CellToWorld method of the grid.
    {
       if(inputManager.IsPointerOverUI())
       {
           return;
       }
        //get the mouse position and convert it to a grid position using the WorldToCell method of the grid
        Vector3 mousePos = inputManager.GetSelectMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePos);

        buildingState.OnAction(gridPosition); //call the OnAction method of the current building state, which will handle the placement of the object at the specified grid position
    }

    //private bool CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex)
    //{
    //    Vector2Int size = data.objectsData[selectedObjectIndex].Size;

    //    if (IsOverlappingWall(gridPosition, size))     
    //    { 
    //        return false;
    //    }

    //    GridData selectedData = data.objectsData[selectedObjectIndex].ID == 0 ? furnitureData : furnitureData;
    //    return selectedData.CanPlaceObjectAt(gridPosition, size);
    //}
    //private bool IsOverlappingWall(Vector3Int gridPosition, Vector2Int size)
    //{
    //    Vector3 cellSize = grid.cellSize;
    //    Vector3 origin = grid.CellToWorld(gridPosition);

    //    float halfX = size.x * cellSize.x * 0.5f;
    //    float halfZ = size.y * cellSize.z * 0.5f;

    //    Vector3 center = origin + new Vector3(halfX, wallCheckHalfHeight, halfZ);
    //    Vector3 halfExtents = new Vector3(halfX - wallCheckPadding, wallCheckHalfHeight, halfZ - wallCheckPadding);

    //    return Physics.CheckBox(center, halfExtents, Quaternion.identity, wallLayer);
    //}
    private void Update()
    {
        if(buildingState == null)
        {
            return;
        }
        //rotationg object when pressing R key
        if (Input.GetKeyDown(KeyCode.R))
        {
            buildingState.Rotate();
        PlacementResult result = buildingState.UpdateState(grid.WorldToCell(inputManager.GetSelectMapPosition()));
            OnPlacementResult?.Invoke(result);
        }

        //get the mouse position and convert it to a grid position using the WorldToCell method of the grid. Then, set the position of the mouse indicator and cell indicator to the mouse position and grid position, respectively.
        Vector3 mousePos = inputManager.GetSelectMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePos);
        if(lastDetectedPosition != gridPosition)
        {
            PlacementResult result = buildingState.UpdateState(gridPosition);
            OnPlacementResult?.Invoke(result);
            lastDetectedPosition = gridPosition;

        }
       
    }
}
