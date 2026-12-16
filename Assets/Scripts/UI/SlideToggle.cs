using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[System.Serializable]
public class VisibilityGroup
{
    public string name;
    public GameObject[] objects;
    public Behaviour[] components;

    public bool visibleWhenMoved = true;
    public bool hideAfterMovement = true;
}

public class SlideToggle : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private RectTransform target;

    [SerializeField] private KeyCode toggleKey = KeyCode.None;
    [SerializeField] private bool ignoreWhileTyping = true;

    [SerializeField] private Vector2 offset = new Vector2(300f, 0f);
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] private bool startMoved = false;

    [SerializeField] private RectTransform icon;
    [SerializeField] private float iconAngleWhenMoved = 180f;

    [SerializeField] private VisibilityGroup[] groups;

    Vector2 basePos;
    float progress;
    bool moved;
    bool settled = true;

    public bool IsMoved => moved;

    void Awake()
    {
        basePos = target.anchoredPosition;

        if (startMoved)
        {
            moved = true;
            progress = 1f;
            Apply();
        }

        ApplyGroups(true);

        if (button != null) button.onClick.AddListener(Toggle);
    }

    void Update()
    {
        if (toggleKey != KeyCode.None && Input.GetKeyDown(toggleKey) && !(ignoreWhileTyping && TypingInInputField()))
            Toggle();

        float goal = moved ? 1f : 0f;

        if (!Mathf.Approximately(progress, goal))
        {
            float step = duration > 0f ? Time.unscaledDeltaTime / duration : 1f;
            progress = Mathf.MoveTowards(progress, goal, step);
            Apply();
        }

        if (!settled && Mathf.Approximately(progress, goal))
        {
            settled = true;
            ApplyGroups(true);
        }
    }

    public void Toggle() => SetMoved(!moved);
    public void MoveOut() => SetMoved(true);
    public void MoveBack() => SetMoved(false);

    void SetMoved(bool value)
    {
        if (moved == value) return;

        moved = value;
        settled = false;
        ApplyGroups(false);
    }

    void Apply()
    {
        float t = curve.Evaluate(progress);
        target.anchoredPosition = Vector2.LerpUnclamped(basePos, basePos + offset, t);

        if (icon != null)
            icon.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(0f, iconAngleWhenMoved, t));
    }

    void ApplyGroups(bool final)
    {
        if (groups == null) return;

        foreach (var g in groups)
        {
            bool visible = g.visibleWhenMoved == moved;

            if (visible || !g.hideAfterMovement || final)
                SetVisible(g, visible);
        }
    }

    static void SetVisible(VisibilityGroup g, bool visible)
    {
        if (g.objects != null)
            foreach (var o in g.objects)
                if (o != null) o.SetActive(visible);

        if (g.components != null)
            foreach (var c in g.components)
                if (c != null) c.enabled = visible;
    }

    static bool TypingInInputField()
    {
        var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        if (selected == null) return false;

        var tmp = selected.GetComponent<TMP_InputField>();
        if (tmp != null && tmp.isFocused) return true;

        var legacy = selected.GetComponent<InputField>();
        return legacy != null && legacy.isFocused;
    }
}