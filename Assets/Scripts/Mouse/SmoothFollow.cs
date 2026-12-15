using System.Collections.Generic;
using UnityEngine;

public class SmoothFollow : MonoBehaviour
{
    public Transform targetTransform;
    public Transform objectTransform;
    public Vector2 desiredSize;

    [SerializeField] private float distLimit = 20f;
    public CircleCollider2D circleCollider;

    public ISelectionTarget uiTarget;

    [SerializeField] private bool lockRotation = true;
    [SerializeField] private float fixedAngle = 0f;

    [SerializeField] private bool keepScreenSize = true;
    [SerializeField] private Vector2 idleSize = new Vector2(0.4f, 0.4f);

    private SpriteRenderer renderer;
    public float followSpeed = 0.01f;

    public bool following = false;

    private Vector3 baseScale;
    private bool idleMode = true;

    private readonly Dictionary<ISelectionTarget, Vector2> restSizes =
        new Dictionary<ISelectionTarget, Vector2>();

    void Awake()
    {
        renderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        desiredSize = idleSize;
    }

    void Update()
    {
        FollowObject();
    }

    void LateUpdate()
    {
        if (lockRotation)
            transform.rotation = Quaternion.Euler(0f, 0f, fixedAngle);

        if (keepScreenSize)
            transform.localScale = baseScale * ZoomScale.Value;
    }

    private void FollowObject()
    {
        float distance = Vector3.Distance(transform.position, targetTransform.position);

        Vector2 destination;

        if (uiTarget != null)
        {
            idleMode = false;
            desiredSize = GetRestSize(uiTarget);

            if (following || distance <= distLimit)
                destination = uiTarget.WorldCenter;
            else
                destination = targetTransform.position;
        }
        else if (following && circleCollider != null)
        {
            destination = circleCollider.bounds.center;
        }
        else if (!following && objectTransform != null && circleCollider != null && distance <= distLimit)
        {
            destination = circleCollider.bounds.center;
        }
        else
        {
            destination = targetTransform.position;
        }

        transform.position = Vector2.Lerp(transform.position, destination, followSpeed);

        Vector2 world = Abs(desiredSize);
        if (idleMode && keepScreenSize) world *= ZoomScale.Value;

        Vector3 scale = transform.lossyScale;
        Vector2 local = new Vector2(
            world.x / Mathf.Max(0.0001f, Mathf.Abs(scale.x)),
            world.y / Mathf.Max(0.0001f, Mathf.Abs(scale.y)));

        renderer.size = Vector2.Lerp(renderer.size, local, 0.1f);
    }

    private Vector2 GetRestSize(ISelectionTarget target)
    {
        if (!restSizes.TryGetValue(target, out Vector2 stored))
        {
            stored = Abs(target.WorldSize) / ZoomScale.Value;
            restSizes[target] = stored;
        }
        return stored * ZoomScale.Value;
    }

    public void RefreshTargetSize(ISelectionTarget target)
    {
        if (target != null)
            restSizes[target] = Abs(target.WorldSize) / ZoomScale.Value;
    }

    public void ClearSizeCache()
    {
        restSizes.Clear();
    }

    private static Vector2 Abs(Vector2 v)
    {
        return new Vector2(Mathf.Abs(v.x), Mathf.Abs(v.y));
    }

    public void ChangeSize(Vector2 bounds)
    {
        idleMode = false;
        desiredSize = Abs(bounds);
    }

    public void ShowIdleSize()
    {
        idleMode = true;
        desiredSize = idleSize;
    }
}