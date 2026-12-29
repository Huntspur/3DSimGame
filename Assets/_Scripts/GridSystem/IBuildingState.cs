using UnityEngine;

public interface IBuildingState
{
    void EndState();
    void OnAction(Vector3Int gridPosition);
    PlacementResult UpdateState(Vector3Int gridPosition);

    void Rotate();
}