using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlanetControlPanel : MonoBehaviour
{
    [System.Serializable]
    public class PartControls
    {
        public PlanetPart part;
        public Toggle lockToggle;
        public Button rerollButton;
    }

    [SerializeField] private PixelPlanet planet;

    [Header("Seed")]
    [SerializeField] private TMP_InputField codeField;
    [SerializeField] private Button copyButton;
    [SerializeField] private GameObject copiedFeedback;

    [Header("generate")]
    [SerializeField] private Button generateButton;
    [SerializeField] private PartControls[] parts;

    [Header("Adjusts")]
    [SerializeField] private Slider rotationSlider;
    [SerializeField] private Slider tiltSlider;
    [SerializeField] private Slider cloudsSlider;
    [SerializeField] private LightDial lightDial;

    [SerializeField] private float cloudThresholdMin = 0.4f;
    [SerializeField] private float cloudThresholdMax = 0.8f;

    void Awake()
    {
        if (generateButton != null)
            generateButton.onClick.AddListener(planet.GenerateSystem);

        if (codeField != null)
            codeField.onEndEdit.AddListener(OnCodeSubmitted);

        if (copyButton != null)
            copyButton.onClick.AddListener(CopyCode);

        foreach (var p in parts)
        {
            var part = p.part;

            if (p.lockToggle != null)
            {
                p.lockToggle.SetIsOnWithoutNotify(planet.IsLocked(part));
                p.lockToggle.onValueChanged.AddListener(v => planet.SetLocked(part, v));
            }

            if (p.rerollButton != null)
                p.rerollButton.onClick.AddListener(() => planet.RerollPart(part));
        }

        if (rotationSlider != null)
        {
            rotationSlider.minValue = -planet.rotationSpeedRange.y;
            rotationSlider.maxValue = planet.rotationSpeedRange.y;
            rotationSlider.onValueChanged.AddListener(v => planet.targetRotationSpeed = v);
        }

        if (tiltSlider != null)
        {
            tiltSlider.minValue = planet.tiltRange.x;
            tiltSlider.maxValue = planet.tiltRange.y;
            tiltSlider.onValueChanged.AddListener(v => planet.axialTilt = v);
        }

        if (cloudsSlider != null)
        {
            cloudsSlider.minValue = 0f;
            cloudsSlider.maxValue = 1f;
            cloudsSlider.onValueChanged.AddListener(
                v => planet.cloudThreshold = Mathf.Lerp(cloudThresholdMax, cloudThresholdMin, v));
        }

        if (lightDial != null)
            lightDial.Changed += OnLightChanged;
    }

    void OnEnable()
    {
        planet.Generated += SyncUI;
        planet.CodeChanged += SyncCode;
        if (planet.IsGenerated) SyncUI();
        
    }

    void OnDisable()
    {
        planet.Generated -= SyncUI;
        planet.CodeChanged -= SyncCode;
    }

    void SyncCode()
    {
        if (codeField != null && !codeField.isFocused)
            codeField.SetTextWithoutNotify(planet.WorldCode);
    }

    void OnCodeSubmitted(string text)
    {
        if (text.Trim() == planet.WorldCode) return;

        if (!planet.TryApplyCode(text))
        {
            Debug.Log($"Código recusado: '{text}' ({text.Length} caracteres)");
            codeField.SetTextWithoutNotify(planet.WorldCode);
        }
    }

    void CopyCode()
    {
        GUIUtility.systemCopyBuffer = planet.WorldCode;

        if (copiedFeedback != null)
        {
            StopAllCoroutines();
            StartCoroutine(ShowCopied());
        }
    }

    IEnumerator ShowCopied()
    {
        copiedFeedback.SetActive(true);
        yield return new WaitForSecondsRealtime(1f);
        copiedFeedback.SetActive(false);
    }

    void OnLightChanged(Vector2 xy)
    {
        planet.lightDir = new Vector3(xy.x, xy.y, planet.lightDir.z);
    }

    void SyncUI()
    {
        if (codeField != null) codeField.SetTextWithoutNotify(planet.WorldCode);
        if (rotationSlider != null) rotationSlider.SetValueWithoutNotify(planet.targetRotationSpeed);
        if (tiltSlider != null) tiltSlider.SetValueWithoutNotify(planet.axialTilt);

        if (cloudsSlider != null)
            cloudsSlider.SetValueWithoutNotify(
                Mathf.InverseLerp(cloudThresholdMax, cloudThresholdMin, planet.cloudThreshold));

        if (lightDial != null)
            lightDial.SetValueWithoutNotify(new Vector2(planet.lightDir.x, planet.lightDir.y));
    }
}