using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{
    [SerializeField] 
    private EconomyManager economyManager;

    [SerializeField]
    private List<GameObject> placedGameObjects = new();
    private List<ObjectData> placedData = new();
    public int PlaceObject(ObjectData data, Vector3 position, Quaternion rotation)
    {
        GameObject newObj = Instantiate(data.prefab, position, rotation);

        

        Renderer[] renderers = newObj.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                b.Encapsulate(renderers[i].bounds);

            newObj.transform.position += new Vector3(position.x - b.min.x, 0, position.z - b.min.z);
        }

        if (newObj.TryGetComponent(out MachineIncome income))
        {
            income.Initialise(economyManager, data.CashReward, data.TimeBetweenRewards);
        }

        placedGameObjects.Add(newObj);
        placedData.Add(data);
        return placedGameObjects.Count - 1;
    }

    public ObjectData RemoveObjectAt(int index)
    {
        if (index < 0 || index >= placedGameObjects.Count || placedGameObjects[index] == null)
            return null;

        Destroy(placedGameObjects[index]);
        placedGameObjects[index] = null;
        return placedData[index];
    }
}
