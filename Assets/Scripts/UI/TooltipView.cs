using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class TooltipView : MonoBehaviour
{
    public static TooltipView Instance { get; private set; }

    [SerializeField] private TMP_Text label;
    [SerializeField] private float maxWidth = 220f;
    [SerializeField] private Vector2 padding = new Vector2(8f, 5f);
    [SerializeField] private float showDelay = 0.45f;
    [SerializeField] private float fadeSpeed = 12f;
    [SerializeField] private Vector2 cursorOffset = new Vector2(14f, -14f);
    [SerializeField] private float pinGap = 10f;

    RectTransform root;
    CanvasGroup group;
    Canvas canvas;
    Camera cam;

    object owner;
    string text;
    float delay, timer;
    bool textApplied;

    bool pinned;
    Transform pinAnchor;
    float pinRadius;

    void Awake()
    {
        Instance = this;
        root = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;

        root.anchorMin = new Vector2(0.5f, 0.5f);
        root.anchorMax = new Vector2(0.5f, 0.5f);

        var labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = padding;
        labelRect.offsetMax = -padding;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Request(object requester, string message, float customDelay = -1f)
    {
        owner = requester;
        text = message;
        delay = customDelay >= 0f ? customDelay : showDelay;
        timer = 0f;
        textApplied = false;

        pinned = false;
        pinAnchor = null;
    }

    public void RequestPinned(object requester, string message, Transform anchor, float worldRadius)
    {
        owner = requester;
        text = message;
        delay = 0f;
        timer = 0f;
        textApplied = false;

        pinned = true;
        pinAnchor = anchor;
        pinRadius = worldRadius;
    }

    public void Cancel(object requester)
    {
        if (owner != requester) return;

        owner = null;
        pinned = false;
        pinAnchor = null;
    }

    void Update()
    {
        if (pinned && pinAnchor == null)
        {
            owner = null;
            pinned = false;
        }

        bool active = owner != null;

        if (active && !pinned &&
            (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2)))
        {
            owner = null;
            active = false;
        }

        if (active)
        {
            timer += Time.unscaledDeltaTime;

            if (timer >= delay)
            {
                if (!textApplied) ApplyText();

                group.alpha = Mathf.MoveTowards(group.alpha, 1f, fadeSpeed * Time.unscaledDeltaTime);
                Follow();
                return;
            }
        }

        group.alpha = Mathf.MoveTowards(group.alpha, 0f, fadeSpeed * 1.5f * Time.unscaledDeltaTime);
    }

    void ApplyText()
    {
        textApplied = true;
        label.text = text;

        float natural = label.GetPreferredValues(text).x;
        float width = Mathf.Ceil(Mathf.Min(natural, maxWidth)) + 1f;
        float height = label.GetPreferredValues(text, width, 0f).y;

        root.sizeDelta = new Vector2(width + padding.x * 2f, height + padding.y * 2f);
        root.SetAsLastSibling();
    }

    void Follow()
    {
        if (canvas == null) canvas = GetComponentInParent<Canvas>().rootCanvas;

        float scale = canvas.scaleFactor;
        float w = root.rect.width * scale;
        float h = root.rect.height * scale;

        if (pinned && pinAnchor != null)
        {
            FollowAnchor(w, h);
            return;
        }

        Vector2 mouse = Input.mousePosition;

        bool flipX = mouse.x + cursorOffset.x + w > Screen.width;
        bool flipY = mouse.y + cursorOffset.y - h < 0f;

        root.pivot = new Vector2(flipX ? 1f : 0f, flipY ? 0f : 1f);
        SetScreenPosition(new Vector2(
            mouse.x + (flipX ? -cursorOffset.x : cursorOffset.x),
            mouse.y + (flipY ? -cursorOffset.y : cursorOffset.y)));
    }

    void FollowAnchor(float w, float h)
    {
        if (cam == null) cam = Camera.main;

        Vector3 center = cam.WorldToScreenPoint(pinAnchor.position);
        Vector3 edge = cam.WorldToScreenPoint(pinAnchor.position + Vector3.right * pinRadius);
        float radiusPx = Mathf.Abs(edge.x - center.x);

        bool flipX = center.x + radiusPx + pinGap + w > Screen.width;
        float x = flipX ? center.x - radiusPx - pinGap : center.x + radiusPx + pinGap;
        float y = Mathf.Clamp(center.y, h * 0.5f, Screen.height - h * 0.5f);

        root.pivot = new Vector2(flipX ? 1f : 0f, 0.5f);
        SetScreenPosition(new Vector2(x, y));
    }

    void SetScreenPosition(Vector2 screenPos)
    {
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay || canvas.worldCamera == null)
        {
            root.position = new Vector3(screenPos.x, screenPos.y, 0f);
            return;
        }

        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            (RectTransform)canvas.transform, screenPos, canvas.worldCamera, out Vector3 world);

        root.position = world;
    }
}