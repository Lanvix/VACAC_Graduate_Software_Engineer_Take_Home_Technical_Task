using UnityEngine;

public class Product : MonoBehaviour
{
    public float despawnDelay = 3f;
    float beltTime;
    bool despawning;

    void OnCollisionStay(Collision c)
    {
        if (c.gameObject.GetComponent<Conveyor>() != null)
            beltTime += Time.deltaTime;
    }

    void OnCollisionEnter(Collision c)
    {
        if (despawning) return;
        if (c.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            despawning = true;
            if (beltTime > 1f) DeliveryCounter.Count++;
            Destroy(gameObject, despawnDelay);
        }
    }
}