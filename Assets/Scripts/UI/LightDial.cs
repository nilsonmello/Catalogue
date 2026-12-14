using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class LightDial : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform area;
    [SerializeField] private RectTransform knob;
    [SerializeField] private float maxXY = 0.8f;

    public event Action<Vector2> Changed;

    bool dragging;
    Vector2 grabOffset;

    public void OnPointerDown(PointerEventData e)
    {
        dragging = false;

        if (!RectTransformUtility.RectangleContainsScreenPoint(knob, e.position, e.pressEventCamera))
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                area, e.position, e.pressEventCamera, out Vector2 local)) return;

        dragging = true;
        grabOffset = knob.anchoredPosition - local;
    }

    public void OnDrag(PointerEventData e)
    {
        if (!dragging) return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                area, e.position, e.pressEventCamera, out Vector2 local)) return;

        float radius = Radius();
        Vector2 n = Vector2.ClampMagnitude((local + grabOffset) / radius, 1f);
        knob.anchoredPosition = n * radius;
        Changed?.Invoke(n * maxXY);
    }

    public void OnPointerUp(PointerEventData e)
    {
        dragging = false;
    }

    public void SetValueWithoutNotify(Vector2 xy)
    {
        float radius = Radius();
        Vector2 n = Vector2.ClampMagnitude(xy / maxXY, 1f);
        knob.anchoredPosition = n * radius;
    }

    float Radius() => Mathf.Max(1f, Mathf.Min(area.rect.width, area.rect.height) * 0.5f);
}