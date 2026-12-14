using UnityEngine;
using TMPro;

public class InfoPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descText;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private GameObject root;
    [SerializeField] private float refreshInterval = 0.25f;

    [SerializeField] private string nameLabel = "Name";
    [SerializeField] private string descriptionLabel = "Description";

    [Header("Padrão")]
    [SerializeField] private bool alwaysShowDefault = true;
    [SerializeField] private CelestialInfo defaultInfo;

    CelestialInfo current;
    float timer;

    bool UseDefault => alwaysShowDefault && defaultInfo != null;

    void Awake()
    {
        if (alwaysShowDefault && defaultInfo == null)
        {
            var planet = FindFirstObjectByType<PixelPlanet>();
            if (planet != null) defaultInfo = planet.GetComponent<CelestialInfo>();
        }
    }

    void Start()
    {
        Hide();
    }

    void Update()
    {
        if (current == null)
        {
            if (UseDefault) Show(defaultInfo);
            return;
        }

        timer += Time.unscaledDeltaTime;
        if (timer < refreshInterval) return;

        timer = 0f;
        Fill(current);
    }

    public void Show(CelestialInfo info)
    {
        current = info;
        timer = 0f;
        Fill(info);
        root.SetActive(true);
    }

    public void Hide()
    {
        if (UseDefault)
        {
            if (current != defaultInfo || !root.activeSelf) Show(defaultInfo);
            return;
        }

        current = null;
        root.SetActive(false);
    }

    public void ClearTexts()
    {
        SetIfChanged(nameText, "");
        SetIfChanged(descText, "");
        SetIfChanged(statsText, "");
    }

    void Fill(CelestialInfo info)
    {
        SetIfChanged(nameText, Labeled(nameLabel, info.DisplayName));
        SetIfChanged(descText, Labeled(descriptionLabel, info.Description));
        SetIfChanged(statsText, info.GetStatsText());
    }

    static string Labeled(string label, string value)
    {
        return string.IsNullOrEmpty(value) ? "" : InfoFormat.Line(label, value);
    }

    static void SetIfChanged(TMP_Text label, string value)
    {
        if (label != null && label.text != value) label.text = value;
    }
}