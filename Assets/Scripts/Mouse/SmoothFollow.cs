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

    private SpriteRenderer renderer;
    public float followSpeed = 0.01f;

    public bool following = false;

    private readonly Dictionary<ISelectionTarget, Vector2> restSizes =
        new Dictionary<ISelectionTarget, Vector2>();

    void Awake()
    {
        renderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        FollowObject();
    }

    void LateUpdate()
    {
        if (lockRotation)
            transform.rotation = Quaternion.Euler(0f, 0f, fixedAngle);
    }

    private void FollowObject()
    {
        float distance = Vector3.Distance(transform.position, targetTransform.position);

        Vector2 destination;

        if (uiTarget != null)
        {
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
        renderer.size = Vector2.Lerp(renderer.size, Abs(desiredSize), 0.1f);
    }

    private Vector2 GetRestSize(ISelectionTarget target)
    {
        if (!restSizes.TryGetValue(target, out Vector2 size))
        {
            size = Abs(target.WorldSize);
            restSizes[target] = size;
        }
        return size;
    }

    public void RefreshTargetSize(ISelectionTarget target)
    {
        if (target != null)
            restSizes[target] = Abs(target.WorldSize);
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
        desiredSize = Abs(bounds);
    }
}