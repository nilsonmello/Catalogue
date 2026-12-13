using UnityEngine;

public class SmoothFollow : MonoBehaviour
{
    public Transform targetTransform;
    public Transform objectTransform;
    public Vector2 desiredSize;

    [SerializeField] private float distLimit = 20f;
    public CircleCollider2D circleCollider;

    public ISelectionTarget uiTarget;

    private SpriteRenderer renderer;
    public float followSpeed = 0.01f;

    public bool following = false;

    void Awake()
    {
        renderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        FollowObject();
    }

    private void FollowObject()
    {
        float distance = Vector3.Distance(transform.position, targetTransform.position);

        Vector2 destination;

        if (uiTarget != null)
        {
            desiredSize = uiTarget.WorldSize;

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
        renderer.size = Vector2.Lerp(renderer.size, desiredSize, 0.1f);
    }

    public void ChangeSize(Vector2 bounds)
    {
        desiredSize = bounds;
    }
}