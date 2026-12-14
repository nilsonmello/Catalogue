using TMPro;
using UnityEngine;

public class DiscoveryCounter : MonoBehaviour
{
    const string Key = "worlds_generated";

    [SerializeField] private PixelPlanet planet;
    [SerializeField] private TMP_Text label;
    [SerializeField] private string format = "Worlds generated: {0}";
    [SerializeField] private bool persistAcrossSessions = true;

    int count;
    string lastCode;

    void Awake()
    {
        count = persistAcrossSessions ? PlayerPrefs.GetInt(Key, 0) : 0;
        UpdateLabel();
    }

    void OnEnable()
    {
        planet.Generated += OnGenerated;
        if (planet.IsGenerated) OnGenerated();
    }

    void OnDisable()
    {
        planet.Generated -= OnGenerated;
    }

    void OnGenerated()
    {
        string code = planet.WorldCode;
        if (code == lastCode) return;

        lastCode = code;
        count++;

        if (persistAcrossSessions)
        {
            PlayerPrefs.SetInt(Key, count);
            PlayerPrefs.Save();
        }

        UpdateLabel();
    }

    public void ResetCounter()
    {
        count = 0;
        PlayerPrefs.DeleteKey(Key);
        UpdateLabel();
    }

    void UpdateLabel()
    {
        if (label != null)
            label.text = string.Format(format, count.ToString("N0", System.Globalization.CultureInfo.InvariantCulture));
    }
}