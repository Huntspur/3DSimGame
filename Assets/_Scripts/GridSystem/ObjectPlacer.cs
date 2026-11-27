using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> placedGameObjects = new();

    public int PlaceObject(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        GameObject newObj = Instantiate(prefab, position, rotation);

        Renderer[] renderers = newObj.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            { 
                b.Encapsulate(renderers[i].bounds);
            }

            newObj.transform.position += new Vector3(position.x - b.min.x, 0, position.z - b.min.z);
        }

        placedGameObjects.Add(newObj);
        return placedGameObjects.Count - 1;
    }

    public void RemoveObjectAt(int selectedObjectIndex)
    {
        if (placedGameObjects.Count <= selectedObjectIndex || placedGameObjects[selectedObjectIndex] == null) 
        {
            return;
        }
        Destroy(placedGameObjects[selectedObjectIndex]);
        placedGameObjects[selectedObjectIndex] = null; // Set the reference to null instead of removing it from the list
    }
}
