using UnityEngine;
using System.Collections;

public class ScreenshotButton : MonoBehaviour
{
    public CanvasGroup uiCanvasGroup;
    public SpriteRenderer[] sprites;

    [SerializeField] private bool hideUI;
    [SerializeField] private int superSize = 4;

    public void TakeScreenshot()
    {
        StartCoroutine(Capture());
    }

    public IEnumerator Capture()
    {
        if (hideUI)
            uiCanvasGroup.alpha = 0f;

        SetSprites(false);

        yield return new WaitForEndOfFrame();

        Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture(superSize);

        if (hideUI)
            uiCanvasGroup.alpha = 1f;

        SetSprites(true);

        string fileName = $"print_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
        string path = System.IO.Path.Combine(Application.persistentDataPath, fileName);
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        Destroy(tex);

        Debug.Log("Print salvo em: " + path);
    }

    private void SetSprites(bool visible)
    {
        foreach (var sr in sprites)
        {
            if (sr != null)
                sr.enabled = visible;
        }
    }
}