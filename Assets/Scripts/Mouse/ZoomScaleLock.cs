using UnityEngine;

[DefaultExecutionOrder(50)]
public class ZoomScaleLock : MonoBehaviour
{
    Vector3 baseScale;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void LateUpdate()
    {
        transform.localScale = baseScale * ZoomScale.Value;
    }
}