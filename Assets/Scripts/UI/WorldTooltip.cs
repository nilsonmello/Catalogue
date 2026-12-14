using UnityEngine;
using UnityEngine.EventSystems;

public class WorldTooltip : MonoBehaviour
{
    [SerializeField] private ColliderCheck selector;
    [SerializeField] private Camera cam;
    [SerializeField] private float hoverDelay = 0.25f;

    [SerializeField] private bool pinOnSelect = true;
    [SerializeField] private bool hideHoverForSelected = true;

    CelestialInfo hovered;
    bool hoverShowing;

    Collider2D pinnedCollider;
    bool isPinned;

    void Start()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        var view = TooltipView.Instance;
        if (view == null) return;

        Collider2D selected = selector != null ? selector.SelectedCollider : null;

        if (pinOnSelect && selected != null)
        {
            var info = selected.GetComponent<CelestialInfo>();

            if (info != null)
            {
                if (!isPinned || pinnedCollider != selected)
                {
                    view.RequestPinned(this, BuildText(info), selected.transform, selected.bounds.extents.x);
                    pinnedCollider = selected;
                    isPinned = true;
                }

                hovered = null;
                hoverShowing = false;
                return;
            }
        }

        if (isPinned)
        {
            view.Cancel(this);
            isPinned = false;
            pinnedCollider = null;
            hovered = null;
            hoverShowing = false;
        }

        HandleHover(view);
    }

    void HandleHover(TooltipView view)
    {
        if (hoverShowing && hovered == null)
        {
            view.Cancel(this);
            hoverShowing = false;
        }

        CelestialInfo hit = FindHovered();
        if (hit == hovered) return;

        hovered = hit;

        if (hit != null)
        {
            view.Request(this, BuildText(hit), hoverDelay);
            hoverShowing = true;
        }
        else
        {
            view.Cancel(this);
            hoverShowing = false;
        }
    }

    CelestialInfo FindHovered()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return null;

        Vector2 point = cam.ScreenToWorldPoint(Input.mousePosition);

        Collider2D best = null;
        foreach (var c in Physics2D.OverlapPointAll(point))
        {
            if (!c.CompareTag("Selectable")) continue;

            if (best == null || c.bounds.size.x < best.bounds.size.x)
                best = c;
        }

        if (best == null) return null;
        if (hideHoverForSelected && selector != null && best == selector.SelectedCollider) return null;

        return best.GetComponent<CelestialInfo>();
    }

    static string BuildText(CelestialInfo info)
    {
        if (string.IsNullOrEmpty(info.Description)) return info.DisplayName;

        return $"{info.DisplayName}\n<color={InfoFormat.LabelColor}>{info.Description}</color>";
    }
}