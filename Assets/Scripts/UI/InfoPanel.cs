using UnityEngine;
using TMPro;

public class InfoPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descText;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private GameObject root;
    [SerializeField] private float refreshInterval = 0.25f;

    CelestialInfo current;
    float timer;

    void Awake()
    {
        Hide();
    }

    void Update()
    {
        if (current == null) return;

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
        SetIfChanged(nameText, info.DisplayName);
        SetIfChanged(descText, info.Description);
        SetIfChanged(statsText, info.GetStatsText());
    }

    static void SetIfChanged(TMP_Text label, string value)
    {
        if (label != null && label.text != value) label.text = value;
    }
}