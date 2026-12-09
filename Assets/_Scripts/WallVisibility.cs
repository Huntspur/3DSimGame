
using UnityEngine;

public class WallVisibility : MonoBehaviour
{
    [SerializeField]
    private Transform roomCenter;

    [SerializeField]
    private Camera cam;

    [SerializeField]
    private float hideBias = 0.05f;

    [SerializeField]
    private Material normalMaterial;

    [SerializeField]
    private Material alternativeMaterial;

    private Renderer[] renderers;
    private Material[][] originalMaterials;
    private Vector3 wallCenter;

    private bool currentlyHidden;

    private void Awake()
    {
        if (cam == null)
        {
            cam = Camera.main;
        }

        if (roomCenter == null || cam == null)
        {
            Debug.LogError("WallVisibility: Missing roomCenter or camera reference.", this);
            enabled = false;
            return;
        }

        renderers = GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            Debug.LogError("WallVisibility: No renderers found.", this);
            enabled = false;
            return;
        }

        Bounds b = renderers[0].bounds;

        for (int i = 1; i < renderers.Length; i++)
        {
            b.Encapsulate(renderers[i].bounds);
        }

        wallCenter = b.center;

        originalMaterials = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].sharedMaterials;
        }
    }

    private void LateUpdate()
    {
        Vector3 interior = roomCenter.position - wallCenter;   // wall -> inside of room
        Vector3 toCam = cam.transform.position - wallCenter;   // wall -> camera

        interior.y = 0;
        toCam.y = 0;

        // Negative = camera is on the outside, so it is viewing the back of the wall
        float dot = Vector3.Dot(interior.normalized, toCam.normalized);

        bool hide = dot < -hideBias;

        if (hide != currentlyHidden)
        {
            currentlyHidden = hide;
            UpdateMaterials(hide);
        }
    }

    private void UpdateMaterials(bool hide)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (hide)
            {
                Material[] materials = renderers[i].sharedMaterials;

                for (int j = 0; j < materials.Length; j++)
                {
                    materials[j] = alternativeMaterial;
                }

                renderers[i].sharedMaterials = materials;
            }
            else
            {
                renderers[i].sharedMaterials = originalMaterials[i];
            }
        }
    }
}
