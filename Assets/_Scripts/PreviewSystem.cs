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



    public void UpdatePreviewPosition(Vector3 cellPosition, bool validity, Vector3 objectOffset = default)
    {
        if (previewObject != null)
        {
            MovePreview(cellPosition + objectOffset);
            ApplyFeedbackToPreview(validity);
        }

        MoveCursor(cellPosition);
        ApplyFeedbackToCursor(validity);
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

    private void MovePreview(Vector3 position)
    {
        previewObject.transform.position = new Vector3(position.x, position.y + previewOffset, position.z);

        Renderer[] renderers = previewObject.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                b.Encapsulate(renderers[i].bounds);

            previewObject.transform.position += new Vector3(position.x - b.min.x, 0, position.z - b.min.z);
        }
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
    internal void UpdatePreviewRotation(Quaternion quaternion)
    {
        previewObject.transform.rotation = quaternion;
    }
}
