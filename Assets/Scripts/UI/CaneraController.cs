using UnityEngine;
using UnityEngine.EventSystems;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [SerializeField] private float zoomInLimit = 0.4f;
    [SerializeField] private float zoomOutLimit = 1.5f;
    [SerializeField, Range(0.02f, 0.4f)] private float scrollStep = 0.12f;
    [SerializeField] private float zoomSmoothTime = 0.12f;
    [SerializeField] private bool zoomToCursor = true;

    [SerializeField] private float maxPan = 3f;
    [SerializeField] private float panSmoothTime = 0.08f;
    [SerializeField] private bool springBack = false;
    [SerializeField] private float springBackDelay = 0.8f;

    [SerializeField] private KeyCode resetKey = KeyCode.None;
    [SerializeField] private bool ignoreWhenOverUI = true;

    public float DefaultSize { get; private set; }
    public float MinSize { get; private set; }
    public float MaxSize { get; private set; }

    Camera cam;
    Vector3 home;
    float targetSize, sizeVelocity;
    Vector2 offset, targetOffset, offsetVelocity;
    Vector2 lastMouse;
    bool dragging;
    float idleTimer;

    void Awake()
    {
        cam = GetComponent<Camera>();

        if (!cam.orthographic)
        {
            Debug.LogWarning("only orthografic");
            enabled = false;
            return;
        }

        home = transform.position;
        DefaultSize = cam.orthographicSize;
        MinSize = DefaultSize * zoomInLimit;
        MaxSize = DefaultSize * zoomOutLimit;
        targetSize = DefaultSize;
        ZoomScale.Register(cam, DefaultSize);
    }

    void LateUpdate()
    {
        HandleScroll();
        HandleDrag();

        if (resetKey != KeyCode.None && Input.GetKeyDown(resetKey)) ResetView();

        ApplyZoom();
        ApplyPan();
    }

    public void ResetView()
    {
        targetSize = DefaultSize;
        targetOffset = Vector2.zero;
    }

    bool PointerOverUI() =>
        ignoreWhenOverUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

    void HandleScroll()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) < 0.01f || PointerOverUI()) return;

        targetSize = Mathf.Clamp(targetSize * Mathf.Pow(1f - scrollStep, scroll), MinSize, MaxSize);
    }

    void HandleDrag()
    {
        bool pressed = Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2);
        bool held = Input.GetMouseButton(1) || Input.GetMouseButton(2);
        Vector2 mouse = Input.mousePosition;

        if (pressed && !PointerOverUI()) dragging = true;
        if (!held) dragging = false;

        if (dragging)
        {
            float worldPerPixel = 2f * cam.orthographicSize / Screen.height;
            targetOffset -= (mouse - lastMouse) * worldPerPixel;
            idleTimer = 0f;
        }
        else if (springBack)
        {
            idleTimer += Time.unscaledDeltaTime;
            if (idleTimer >= springBackDelay) targetOffset = Vector2.zero;
        }

        lastMouse = mouse;
        targetOffset = Vector2.ClampMagnitude(targetOffset, PanLimit());
    }

    float PanLimit()
    {
        float size = cam.orthographicSize;
        float factor = size >= DefaultSize
            ? Mathf.InverseLerp(MaxSize, DefaultSize, size)
            : DefaultSize / size;

        return maxPan * factor;
    }

    void ApplyZoom()
    {
        float current = cam.orthographicSize;
        float next = Mathf.SmoothDamp(current, targetSize, ref sizeVelocity, zoomSmoothTime,
                                      Mathf.Infinity, Time.unscaledDeltaTime);

        if (Mathf.Approximately(next, current)) return;

        Vector3 before = cam.ScreenToWorldPoint(Input.mousePosition);
        cam.orthographicSize = next;

        if (zoomToCursor)
        {
            Vector3 after = cam.ScreenToWorldPoint(Input.mousePosition);
            Vector2 shift = before - after;
            offset += shift;
            targetOffset += shift;
        }
    }

    void ApplyPan()
    {
        offset = Vector2.SmoothDamp(offset, targetOffset, ref offsetVelocity, panSmoothTime,
                                    Mathf.Infinity, Time.unscaledDeltaTime);

        transform.position = new Vector3(home.x + offset.x, home.y + offset.y, home.z);
    }
}