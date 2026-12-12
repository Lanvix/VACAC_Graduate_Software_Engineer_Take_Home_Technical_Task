using UnityEngine;

public class ProductSpawner : MonoBehaviour
{
    public DragPlacer placer;
    public GameObject[] products;
    public float interval = 2f;
    public float dropHeight = 0.3f;
    public float lifetime = 60f;
    public bool running;

    float timer;

    public void Toggle() { running = !running; }

    void Update()
    {
        if (!running || products.Length == 0) return;

        timer += Time.deltaTime;
        if (timer < interval) return;
        timer = 0f;

        foreach (var piece in placer.placed)
        {
            SnapPoint start = piece.StartPoint;
            if (start == null || start.occupied) continue;   // only the first belt of a line

            Vector3 pos = start.transform.position
                          - start.transform.forward * 0.3f      // step inward, onto the belt
                          + Vector3.up * dropHeight;
            var prefab = products[Random.Range(0, products.Length)];
            Destroy(Instantiate(prefab, pos, Quaternion.identity), lifetime);
        }
    }
}