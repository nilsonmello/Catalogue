using UnityEngine;

public class MouseFollow : MonoBehaviour
{
    private Transform transform;
    private Vector3 mousePosition;

    public float moveSpeed = 0.1f;

    void Awake()
    {
        transform = GetComponent<Transform>();
    }

    void Update()
    {
        FollowMousePos();
    }

    private void FollowMousePos()
    {
        mousePosition = Input.mousePosition;
        mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
        transform.position = Vector2.Lerp(transform.position, mousePosition, moveSpeed);
    }
}