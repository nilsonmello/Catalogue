using UnityEngine;
using UnityEngine.EventSystems;

public interface ISelectionTarget
{
    Vector3 WorldCenter { get; }
    Vector2 WorldSize { get; }
}

[RequireComponent(typeof(RectTransform))]
public class SelectableUI : MonoBehaviour, ISelectionTarget, IPointerEnterHandler, IPointerExitHandler
{
    public Vector2 padding = new Vector2(0.05f, 0.05f);

    RectTransform rect;
    Canvas rootCanvas;
    Camera cam;
    readonly Vector3[] corners = new Vector3[4];

    int cachedFrame = -1;
    Vector3 cachedCenter;
    Vector2 cachedSize;

    public Vector3 WorldCenter { get { Measure(); return cachedCenter; } }
    public Vector2 WorldSize   { get { Measure(); return cachedSize; } }

    void Awake()
    {
        rect = (RectTransform)transform;
    }

    void Measure()
    {
        if (cachedFrame == Time.frameCount) return;
        cachedFrame = Time.frameCount;

        if (rect == null) rect = (RectTransform)transform;
        if (rootCanvas == null)
        {
            var c = GetComponentInParent<Canvas>();
            if (c != null) rootCanvas = c.rootCanvas;
        }
        if (cam == null) cam = Camera.main;

        rect.GetWorldCorners(corners);

        if (rootCanvas != null && rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay && cam != null)
        {
            for (int i = 0; i < 4; i++)
                corners[i] = cam.ScreenToWorldPoint(corners[i]);
        }

        cachedCenter = (corners[0] + corners[2]) * 0.5f;
        cachedSize = new Vector2(
            Mathf.Abs(corners[2].x - corners[0].x),
            Mathf.Abs(corners[2].y - corners[0].y)) + padding * 2f * ZoomScale.Value;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (ColliderCheck.Instance != null) ColliderCheck.Instance.HoverUI(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (ColliderCheck.Instance != null) ColliderCheck.Instance.ReleaseUI(this, false);
    }

    void OnDisable()
    {
        if (ColliderCheck.Instance != null) ColliderCheck.Instance.ReleaseUI(this, true);
    }
}