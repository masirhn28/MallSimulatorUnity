using UnityEngine;
using UnityEngine.EventSystems;
public class MobileLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public Vector2 Delta { get; private set; }
    public void OnPointerDown(PointerEventData e) { Delta = Vector2.zero; }
    public void OnDrag(PointerEventData e) { Delta += e.delta; }
    public Vector2 ConsumeDelta() { Vector2 d = Delta; Delta = Vector2.zero; return d; }
}
