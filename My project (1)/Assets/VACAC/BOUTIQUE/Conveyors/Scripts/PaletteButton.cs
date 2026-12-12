using UnityEngine;
using UnityEngine.EventSystems;

public class PaletteButton : MonoBehaviour, IPointerDownHandler
{
    public DragPlacer placer;
    public int index;
    public void OnPointerDown(PointerEventData e) { placer.BeginDrag(index);  }
}