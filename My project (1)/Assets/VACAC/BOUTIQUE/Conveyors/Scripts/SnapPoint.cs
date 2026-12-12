using UnityEngine;

public class SnapPoint : MonoBehaviour
{
    public bool occupied;

    void OnDrawGizmos()
    {
        Gizmos.color = occupied ? Color.red : Color.green;
        Gizmos.DrawSphere(transform.position, 0.2f);
        Gizmos.DrawRay(transform.position, transform.forward * 0.3f);
    }
}