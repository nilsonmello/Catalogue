using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ColliderCheck : MonoBehaviour
{
    public static ColliderCheck Instance { get; private set; }

    public SmoothFollow follow;
    public InfoPanel infoPanel;

    public bool lockOnUIClick = false;
    public bool blockWorldClicksOverUI = false;

    public event Action<Collider2D> SelectionChanged;
    public Collider2D SelectedCollider => hasSelectedWorld ? selectedCollider : null;

    private Vector2 mousePosition;

    private ISelectionTarget hoveredUI;
    private OrbitPath currentPath;

    private Collider2D selectedCollider;
    private bool hasSelectedWorld;

    private ISelectionTarget pressedUI;
    private ISelectionTarget pendingRelease;
    private ISelectionTarget queuedHover;

    private readonly List<Collider2D> hovered = new List<Collider2D>();

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (hasSelectedWorld && selectedCollider == null)
        {
            ResetFollow();

            if (hoveredUI != null)
                HoverUI(hoveredUI);
        }

        if (Input.GetMouseButtonDown(0))
        {
            pressedUI = hoveredUI;
            CheckClick();
        }

        if (pressedUI != null && !Input.GetMouseButton(0))
        {
            EndPress();
        }
    }

    void EndPress()
    {
        pressedUI = null;

        var released = pendingRelease;
        var entered = queuedHover;
        pendingRelease = null;
        queuedHover = null;

        if (released != null) ReleaseUI(released, false);
        if (entered != null) HoverUI(entered);
    }

    public void HoverUI(ISelectionTarget target)
    {
        if (pressedUI != null && target != pressedUI)
        {
            queuedHover = target;
            return;
        }

        if (target == pendingRelease) pendingRelease = null;

        hoveredUI = target;

        if (follow.following) return;

        follow.objectTransform = null;
        follow.circleCollider = null;
        follow.uiTarget = target;
        follow.ChangeSize(target.WorldSize);
    }

    public void ReleaseUI(ISelectionTarget target, bool force)
    {
        if (force)
        {
            if (pressedUI == target) pressedUI = null;
            if (pendingRelease == target) pendingRelease = null;
            if (queuedHover == target) queuedHover = null;
        }
        else
        {
            if (queuedHover == target)
            {
                queuedHover = null;
                return;
            }

            if (pressedUI != null && pressedUI == target)
            {
                pendingRelease = target;
                return;
            }
        }

        if (hoveredUI == target) hoveredUI = null;

        if (follow.uiTarget == target && (force || !follow.following))
        {
            ResetFollow();
        }
    }

    void SetPath(OrbitPath path)
    {
        if (currentPath != null) currentPath.SetVisible(false);
        currentPath = path;
        if (currentPath != null) currentPath.SetVisible(true);
    }

    public void SelectCollider(Collider2D target)
    {
        if (target == null) return;

        CircleCollider2D targetCircle = target.GetComponent<CircleCollider2D>();

        selectedCollider = target;
        hasSelectedWorld = true;

        follow.following = true;
        follow.uiTarget = null;
        follow.objectTransform = target.transform;
        follow.circleCollider = targetCircle;

        if (targetCircle != null)
        {
            follow.ChangeSize(new Vector2(targetCircle.radius * 2, targetCircle.radius * 2));
        }

        if (infoPanel != null)
        {
            var info = target.GetComponent<CelestialInfo>();
            if (info != null) infoPanel.Show(info);
            else infoPanel.Hide();
        }

        SetPath(target.GetComponent<OrbitPath>());
        SelectionChanged?.Invoke(target);
    }

    void CheckClick()
    {
        if (hoveredUI != null)
        {
            if (!lockOnUIClick) return;

            bool hadSelection = hasSelectedWorld;
            hasSelectedWorld = false;
            selectedCollider = null;

            follow.following = true;
            follow.objectTransform = null;
            follow.circleCollider = null;
            follow.uiTarget = hoveredUI;
            follow.ChangeSize(hoveredUI.WorldSize);

            if (infoPanel != null) infoPanel.Hide();
            SetPath(null);

            if (hadSelection) SelectionChanged?.Invoke(null);
            return;
        }

        if (blockWorldClicksOverUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        Collider2D[] hits = Physics2D.OverlapPointAll(mousePosition);
        Collider2D clickedSelectable = null;

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Selectable")) continue;

            if (clickedSelectable == null || hit.bounds.size.x < clickedSelectable.bounds.size.x)
            {
                clickedSelectable = hit;
            }
        }

        if (clickedSelectable != null)
        {
            SelectCollider(clickedSelectable);
        }
        else
        {
            ResetFollow();
        }
    }

    void ResetFollow()
    {
        bool hadSelection = hasSelectedWorld;

        hasSelectedWorld = false;
        selectedCollider = null;

        follow.following = false;
        follow.uiTarget = null;
        follow.objectTransform = null;
        follow.circleCollider = null;
        follow.ChangeSize(new Vector2(0.4f, 0.4f));

        if (infoPanel != null) infoPanel.Hide();
        SetPath(null);

        if (hadSelection) SelectionChanged?.Invoke(null);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Selectable")) return;

        if (!hovered.Contains(other)) hovered.Add(other);
        RefreshHover();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Selectable")) return;

        if (!hovered.Contains(other)) hovered.Add(other);
        RefreshHover();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Selectable")) return;

        hovered.Remove(other);
        RefreshHover();
    }

    void RefreshHover()
    {
        if (follow.following || hoveredUI != null) return;

        hovered.RemoveAll(c => c == null);

        Collider2D best = null;
        foreach (Collider2D c in hovered)
        {
            if (best == null || c.bounds.size.x < best.bounds.size.x)
            {
                best = c;
            }
        }

        if (best != null) ApplyHoverTarget(best);
        else ResetFollow();
    }

    void ApplyHoverTarget(Collider2D other)
    {
        CircleCollider2D targetCircle = other.GetComponent<CircleCollider2D>();
        follow.uiTarget = null;
        follow.objectTransform = other.transform;
        follow.circleCollider = targetCircle;

        if (targetCircle != null)
        {
            follow.ChangeSize(new Vector2(targetCircle.radius * 2, targetCircle.radius * 2));
        }
    }
}