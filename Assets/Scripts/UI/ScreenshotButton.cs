using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenshotButton : MonoBehaviour
{
    const string KeySuperSize = "screenshot_supersize";
    const int MaxTextureSide = 16384;

    public CanvasGroup uiCanvasGroup;
    public SpriteRenderer[] sprites;
    [SerializeField] private Toggle toggleUI;
    public bool hideUI;
    [SerializeField] private PixelPlanet planet;

    [SerializeField, Min(1)] private int superSize = 4;
    [SerializeField, Min(1)] private int maxSuperSize = 8;
    [SerializeField] private Slider qualitySlider;
    [SerializeField] private TMP_Text qualityLabel;
    [SerializeField] private string qualityFormat = "{0}x  ({1}×{2})";
    [SerializeField] private bool rememberQuality = true;

    [SerializeField] private Image flashImage;
    [SerializeField, Range(0f, 1f)] private float flashPeak = 0.85f;
    [SerializeField] private float flashDuration = 0.25f;
    [SerializeField] private AudioClip shutterClip;
    [SerializeField, Range(0f, 1f)] private float shutterVolume = 1f;
    [SerializeField] private CatalogueAudio catalogueAudio;

    [SerializeField] private TMP_Text messageLabel;
    [SerializeField] private string savedMessage = "print saved: {0}";
    [SerializeField] private string copiedSuffix = "\ncopied to clipboard";
    [SerializeField] private string pathCopiedSuffix = "\nfile path copied";
    [SerializeField] private string failedMessage = "could not save print";
    [SerializeField] private float messageSeconds = 2.5f;
    [SerializeField] private float messageFade = 0.4f;

    [SerializeField] private bool copyToClipboard = true;
    [SerializeField] private int clipboardMaxSide = 2048;

    bool busy;
    int lastWidth, lastHeight;
    Coroutine flashRoutine, messageRoutine;

    void Awake()
    {
        if (rememberQuality)
            superSize = PlayerPrefs.GetInt(KeySuperSize, superSize);

        superSize = Mathf.Clamp(superSize, 1, Mathf.Max(1, maxSuperSize));

        if (flashImage != null)
        {
            flashImage.raycastTarget = false;
            SetImageAlpha(flashImage, 0f);
        }

        if (messageLabel != null) messageLabel.alpha = 0f;
    }

    void OnEnable()
    {
        if (toggleUI != null)
        {
            hideUI = toggleUI.isOn;
            toggleUI.onValueChanged.AddListener(OnToggleUI);
        }

        if (qualitySlider != null)
        {
            qualitySlider.minValue = 1;
            qualitySlider.maxValue = Mathf.Max(1, maxSuperSize);
            qualitySlider.wholeNumbers = true;
            qualitySlider.SetValueWithoutNotify(superSize);
            qualitySlider.onValueChanged.AddListener(OnQualitySlider);
        }

        RefreshQualityLabel();
    }

    void OnDisable()
    {
        if (toggleUI != null) toggleUI.onValueChanged.RemoveListener(OnToggleUI);
        if (qualitySlider != null) qualitySlider.onValueChanged.RemoveListener(OnQualitySlider);
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
            RefreshQualityLabel();
    }

    void OnToggleUI(bool value) => hideUI = value;

    void OnQualitySlider(float value)
    {
        superSize = Mathf.Clamp(Mathf.RoundToInt(value), 1, Mathf.Max(1, maxSuperSize));

        if (rememberQuality) PlayerPrefs.SetInt(KeySuperSize, superSize);

        RefreshQualityLabel();
    }

    void RefreshQualityLabel()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        if (qualityLabel == null) return;

        int size = EffectiveSuperSize();
        qualityLabel.text = string.Format(qualityFormat, size, Screen.width * size, Screen.height * size);
    }

    int EffectiveSuperSize()
    {
        int limit = Mathf.Min(
            Mathf.Max(1, maxSuperSize),
            MaxTextureSide / Mathf.Max(1, Screen.width),
            MaxTextureSide / Mathf.Max(1, Screen.height));

        return Mathf.Clamp(superSize, 1, Mathf.Max(1, limit));
    }

    public void TakeScreenshot()
    {
        if (!busy) StartCoroutine(Capture());
    }

    public IEnumerator Capture()
    {
        if (busy) yield break;
        busy = true;

        ResetFeedback();

        bool hide = hideUI;
        int size = EffectiveSuperSize();

        if (hide && uiCanvasGroup != null) uiCanvasGroup.alpha = 0f;
        SetSprites(false);

        yield return new WaitForEndOfFrame();

        Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture(size);

        if (hide && uiCanvasGroup != null) uiCanvasGroup.alpha = 1f;
        SetSprites(true);

        string fileName = BuildFileName();
        string path = Path.Combine(Application.persistentDataPath, fileName);
        string clipboardSuffix = "";
        bool saved = false;

        try
        {
            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(path, png);
            saved = true;

            if (copyToClipboard)
                clipboardSuffix = CopyToClipboard(tex, png, path);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Falha ao salvar o print: " + e.Message);
        }
        finally
        {
            Destroy(tex);
        }

        busy = false;

        if (saved)
        {
            Debug.Log("Print salvo em: " + path);
            PlayShutter();
            PlayFlash();
            ShowMessage(string.Format(savedMessage, fileName) + clipboardSuffix);
        }
        else
        {
            ShowMessage(failedMessage);
        }
    }

    string CopyToClipboard(Texture2D tex, byte[] png, string path)
    {
        if (ClipboardImage.IsSupported && ClipboardImage.TryCopy(tex, png, clipboardMaxSide))
            return copiedSuffix;

        GUIUtility.systemCopyBuffer = path;
        return pathCopiedSuffix;
    }

    string BuildFileName()
    {
        string stamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string code = planet != null && planet.IsGenerated ? SanitizeForFile(planet.WorldCode) : "";

        return string.IsNullOrEmpty(code)
            ? $"print_{stamp}.png"
            : $"print_{code}_{stamp}.png";
    }

    static string SanitizeForFile(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";

        var invalid = Path.GetInvalidFileNameChars();
        var chars = value.Trim().ToCharArray();

        for (int i = 0; i < chars.Length; i++)
            if (System.Array.IndexOf(invalid, chars[i]) >= 0 || chars[i] == ' ')
                chars[i] = '_';

        string clean = new string(chars);
        return clean.Length > 48 ? clean.Substring(0, 48) : clean;
    }

    void SetSprites(bool visible)
    {
        if (sprites == null) return;

        foreach (var sr in sprites)
            if (sr != null) sr.enabled = visible;
    }

    void PlayShutter()
    {
        if (shutterClip == null) return;

        if (catalogueAudio != null)
        {
            catalogueAudio.PlaySfx(shutterClip, shutterVolume);
        }
        else if (Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(shutterClip, Camera.main.transform.position, shutterVolume);
        }
    }

    void PlayFlash()
    {
        if (flashImage == null) return;

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        float t = 0f;

        while (t < flashDuration)
        {
            t += Time.unscaledDeltaTime;
            SetImageAlpha(flashImage, Mathf.Lerp(flashPeak, 0f, t / Mathf.Max(0.0001f, flashDuration)));
            yield return null;
        }

        SetImageAlpha(flashImage, 0f);
        flashRoutine = null;
    }

    void ShowMessage(string text)
    {
        if (messageLabel == null) return;

        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(MessageRoutine(text));
    }

    IEnumerator MessageRoutine(string text)
    {
        messageLabel.text = text;
        messageLabel.alpha = 1f;

        yield return new WaitForSecondsRealtime(messageSeconds);

        float t = 0f;
        while (t < messageFade)
        {
            t += Time.unscaledDeltaTime;
            messageLabel.alpha = Mathf.Lerp(1f, 0f, t / Mathf.Max(0.0001f, messageFade));
            yield return null;
        }

        messageLabel.alpha = 0f;
        messageRoutine = null;
    }

    void ResetFeedback()
    {
        if (flashRoutine != null) { StopCoroutine(flashRoutine); flashRoutine = null; }
        if (messageRoutine != null) { StopCoroutine(messageRoutine); messageRoutine = null; }

        if (flashImage != null) SetImageAlpha(flashImage, 0f);
        if (messageLabel != null) messageLabel.alpha = 0f;
    }

    static void SetImageAlpha(Image img, float a)
    {
        Color c = img.color;
        c.a = a;
        img.color = c;
    }
}