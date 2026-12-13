using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class LightDial : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [SerializeField] private RectTransform area;
    [SerializeField] private RectTransform knob;
    [SerializeField] private float maxXY = 0.8f;

    public event Action<Vector2> Changed;

    public void OnPointerDown(PointerEventData e) => Handle(e);
    public void OnDrag(PointerEventData e) => Handle(e);

    public void SetValueWithoutNotify(Vector2 xy)
    {
        float radius = Radius();
        Vector2 n = Vector2.ClampMagnitude(xy / maxXY, 1f);
        knob.anchoredPosition = n * radius;
    }

    void Handle(PointerEventData e)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                area, e.position, e.pressEventCamera, out Vector2 local)) return;

        float radius = Radius();
        Vector2 n = Vector2.ClampMagnitude(local / radius, 1f);
        knob.anchoredPosition = n * radius;
        Changed?.Invoke(n * maxXY);
    }

    float Radius() => Mathf.Max(1f, Mathf.Min(area.rect.width, area.rect.height) * 0.5f);
}