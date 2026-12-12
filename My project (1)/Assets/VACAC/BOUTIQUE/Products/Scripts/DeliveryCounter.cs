using UnityEngine;
using TMPro;

public class DeliveryCounter : MonoBehaviour
{
    public static int Count;
    public TMP_Text label;

    void Start() { Count = 0; }
    void Update() { label.text = "Delivered: " + Count; }
}