using UnityEngine;

public class ConveyorPiece : MonoBehaviour
{
    public SnapPoint[] snapPoints;

    void Awake()
    {
        if (snapPoints == null || snapPoints.Length == 0)
            snapPoints = GetComponentsInChildren<SnapPoint>();
    }

    public SnapPoint StartPoint
    {
        get
        {
            foreach (var s in snapPoints)
                if (s.name == "Start") return s;
            return null;
        }
    }
}