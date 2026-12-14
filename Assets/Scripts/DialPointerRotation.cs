using UnityEngine;

public class DialPointerRotator : MonoBehaviour
{
    [SerializeField] private LightDial dial;
    [SerializeField] private float angleOffset = 90f;
    [SerializeField] private float deadZone = 0.001f;

    void OnEnable()
    {
        if (dial != null) dial.Changed += OnDialChanged;
    }

    void OnDisable()
    {
        if (dial != null) dial.Changed -= OnDialChanged;
    }

    void OnDialChanged(Vector2 xy)
    {
        if (xy.sqrMagnitude <= deadZone * deadZone) return;

        float angle = Mathf.Atan2(xy.y, xy.x) * Mathf.Rad2Deg;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle + angleOffset);
    }
}