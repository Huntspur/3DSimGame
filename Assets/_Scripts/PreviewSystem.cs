using System;
using UnityEngine;

public class PreviewSystem : MonoBehaviour
{
    [SerializeField]
    private float previewOffset = 0.1f; // Offset to prevent clipping with the grid

    [SerializeField]
    private GameObject cellIndicator;
    private GameObject previewObject;

    [SerializeField]
    private Material previewMaterialPrefab;
    private Material previewMaterialInstance;


    private Renderer cellIndicatorRenderer;
    private void Start()
    {
        previewMaterialInstance = new Material(previewMaterialPrefab);
        cellIndicator.SetActive(false);
        cellIndicatorRenderer = cellIndicator.GetComponentInChildren<Renderer>();
    }

    public void StartShowingPlacementPreview(GameObject prefab, Vector2Int size)
    {
    
        previewObject = Instantiate(prefab);
        PreparePreview(previewObject);
        PrepareCursor(size);
        cellIndicator.SetActive(true);
    }

    private void PrepareCursor(Vector2Int size)
    {
        if(size.x > 0 && size.y > 0)
        {
            cellIndicator.transform.localScale = new Vector3(size.x, 1, size.y);
            cellIndicatorRenderer.material.mainTextureScale = size;
        }
    }

    private void PreparePreview(GameObject previewObject) // This method prepares the preview object by changing its materials to the preview material instance. It iterates through all the renderers in the preview object and replaces their materials with the preview material instance, allowing for a consistent visual representation of the object being placed in the grid.
    {
        Renderer[] renderers = previewObject.GetComponentsInChildren<Renderer>();
        foreach(Renderer renderer in renderers)
        {
            Material[] materials = renderer.materials;
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = previewMaterialInstance;
            }
            renderer.materials = materials;
        }
    }



    private void ApplyFeedbackToPreview(bool validity)
    {
        Color c = validity ? Color.white : Color.red;
        c.a = 0.5f; // Set alpha to 0.5 for transparency
        previewMaterialInstance.color = c;
    }

    private void ApplyFeedbackToCursor(bool validity)
    {
        Color c = validity ? Color.white : Color.red;
        c.a = 0.5f;
        cellIndicatorRenderer.material.color = c;
    }
    public void UpdateCellIndicatorSize(Vector2Int size)
    {
        PrepareCursor(size);
    }
    private void MoveCursor(Vector3 position)
    {
        cellIndicator.transform.position = position;
    }



    internal void StartShowingRemovePreview()
    {
        cellIndicator.SetActive(true);

        PrepareCursor(Vector2Int.one);
        ApplyFeedbackToCursor(false); // Set the cursor color to red for removal preview
    }
    public void StopShowingPreview()
    {
        cellIndicator.SetActive(false);
        if (previewObject != null)
        {
            Destroy(previewObject);
        }
    }
    //placement mode
    public void UpdatePreviewPosition(Vector3 cellPosition, bool validity, Vector3 pivot, Vector2 footprintSize, float angleY)
    {
        if (previewObject != null)
        {
            Vector3 raised = new Vector3(pivot.x, pivot.y + previewOffset, pivot.z);
            ObjectPlacer.PositionObject(previewObject, raised, footprintSize, angleY);
            ApplyFeedbackToPreview(validity);
        }

        MoveCursor(cellPosition);
        ApplyFeedbackToCursor(validity);
    }

    //remove mode
    public void UpdatePreviewPosition(Vector3 cellPosition, bool validity)
    {
        MoveCursor(cellPosition);
        ApplyFeedbackToCursor(validity);
    }
}
