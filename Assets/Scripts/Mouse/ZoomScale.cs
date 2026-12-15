using UnityEngine;

public static class ZoomScale
{
    static Camera cam;
    static float defaultSize = 1f;

    public static void Register(Camera camera, float referenceSize)
    {
        cam = camera;
        defaultSize = Mathf.Max(0.0001f, referenceSize);
    }

    public static float Value => cam != null ? cam.orthographicSize / defaultSize : 1f;
}