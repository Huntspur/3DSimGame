using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> placedGameObjects = new();

    public int PlaceObject(GameObject prefab, Vector3 position)
    {
        GameObject newObj = Instantiate(prefab);
        newObj.transform.position = position;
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
