using UnityEngine;

public class ConveyorPiece : MonoBehaviour
{
    public SnapPoint[] snapPoints;

    void Awake()
    {
        if (snapPoints == null || snapPoints.Length == 0)
            snapPoints = GetComponentsInChildren<SnapPoint>();
    }
}