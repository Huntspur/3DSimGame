using System.Collections.Generic;
using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{
    [SerializeField]
    private EconomyManager economyManager;

    [SerializeField]
    private List<GameObject> placedGameObjects = new();
    private List<ObjectData> placedData = new();

    public int PlaceObject(ObjectData data, Vector3 pivot, Vector2 footprintSize, float angleY)
    {
        GameObject newObj = Instantiate(data.prefab);
        PositionObject(newObj, pivot, footprintSize, angleY);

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

    // pivot = centre of the footprint the object will occupy (after rotation)
    // footprintSize = the UNROTATED footprint in world units (x, z)
    public static void PositionObject(GameObject obj, Vector3 pivot, Vector2 footprintSize, float angleY)
    {
        //Work at 0 degrees, where the measurement is stable
        obj.transform.rotation = Quaternion.identity;
        obj.transform.position = pivot;

        //Put the model's min corner on the min corner of the unrotated footprint,
        //with that footprint centred on the pivot
        MeshRenderer[] renderers = obj.GetComponentsInChildren<MeshRenderer>();
        if (renderers.Length > 0)
        {
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                b.Encapsulate(renderers[i].bounds);

            float targetMinX = pivot.x - footprintSize.x * 0.5f;
            float targetMinZ = pivot.z - footprintSize.y * 0.5f;
            obj.transform.position += new Vector3(targetMinX - b.min.x, 0f, targetMinZ - b.min.z);
        }

        // turn the whole thing around the footprint centre
        obj.transform.RotateAround(pivot, Vector3.up, angleY);
    }
}