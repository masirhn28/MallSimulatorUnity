using UnityEngine;
using UnityEngine.EventSystems;
public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] RectTransform background;
    [SerializeField] RectTransform handle;
    public Vector2 Value { get; private set; }
    public void OnPointerDown(PointerEventData e) { OnDrag(e); }
    public void OnDrag(PointerEventData e)
    {
        if (background == null || handle == null) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(background, e.position, e.pressEventCamera, out Vector2 p);
        float radius = background.sizeDelta.x * .5f;
        Value = Vector2.ClampMagnitude(p / Mathf.Max(1f, radius), 1f);
        handle.anchoredPosition = Value * radius * .55f;
    }
    public void OnPointerUp(PointerEventData e)
    {
        Value = Vector2.zero;
        if (handle != null) handle.anchoredPosition = Vector2.zero;
    }
}
