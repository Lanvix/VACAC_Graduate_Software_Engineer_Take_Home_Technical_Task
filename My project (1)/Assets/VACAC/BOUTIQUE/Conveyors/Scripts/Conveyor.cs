using UnityEngine;

public class Conveyor : MonoBehaviour
{
    public float speed = 1f;
    public Vector3 localDirection = Vector3.up;        //belt's local travel axis
    public Transform startPoint;                               //belt's start point
    public Transform endPoint;                                 //belt's end point
    public static float speedMultiplier = 1f;
    public bool reversed;

    Vector3 Direction
    {
        get
        {
            Vector3 d = (startPoint != null && endPoint != null)
                ? (endPoint.position - startPoint.position).normalized
                : transform.TransformDirection(localDirection).normalized;
            return reversed ? -d : d;
        }
    }
    void OnCollisionStay(Collision collision)
    {
        Rigidbody rb = collision.rigidbody;
        if (rb == null) return;

        rb.WakeUp();   // sleeping bodies stop sending collision events

        Vector3 belt = Direction * speed * speedMultiplier;
        Vector3 v = rb.linearVelocity;
        float y = Mathf.Abs(belt.y) > 0.01f ? belt.y : v.y;
        rb.linearVelocity = new Vector3(belt.x, y, belt.z);
    }
}   