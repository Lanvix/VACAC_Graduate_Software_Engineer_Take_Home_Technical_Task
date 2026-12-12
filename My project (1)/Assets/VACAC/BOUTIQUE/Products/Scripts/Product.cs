using UnityEngine;

public class Product : MonoBehaviour
{
    public float despawnDelay = 3f;
    bool timerStarted;

    void OnCollisionEnter(Collision c)
    {
        if (timerStarted) return;
        if (c.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            timerStarted = true;
            Destroy(gameObject, despawnDelay);
        }
    }
}