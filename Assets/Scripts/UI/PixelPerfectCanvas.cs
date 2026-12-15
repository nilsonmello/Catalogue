using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas), typeof(CanvasScaler))]
public class PixelPerfectCanvas : MonoBehaviour
{
    public enum Rounding { Floor, Round }

    [SerializeField] private float referenceHeight = 270f;
    [SerializeField] private Rounding rounding = Rounding.Floor;
    [SerializeField] private int minScale = 1;
    [SerializeField] private int maxScale = 0;

    CanvasScaler scaler;
    int lastWidth, lastHeight;
    int lastScale;

    void Awake()
    {
        scaler = GetComponent<CanvasScaler>();
        GetComponent<Canvas>().pixelPerfect = true;
        Apply();
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight) Apply();
    }

    void Apply()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float raw = Screen.height / Mathf.Max(1f, referenceHeight);
        int s = rounding == Rounding.Floor ? Mathf.FloorToInt(raw) : Mathf.RoundToInt(raw);
        s = Mathf.Max(minScale, s);
        if (maxScale > 0) s = Mathf.Min(maxScale, s);

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.scaleFactor = s;

        if (s != lastScale)
        {
            lastScale = s;
            if (ColliderCheck.Instance != null && ColliderCheck.Instance.follow != null)
                ColliderCheck.Instance.follow.ClearSizeCache();
        }
    }
}