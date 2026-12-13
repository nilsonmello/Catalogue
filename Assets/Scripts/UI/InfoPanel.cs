using UnityEngine;
using TMPro;

public class InfoPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descText;
    [SerializeField] private GameObject root;

    void Awake()
    {
        Hide();
    }

    public void Show(CelestialInfo info)
    {
        nameText.text = info.DisplayName;
        descText.text = info.Description;
        root.SetActive(true);
    }

    public void Hide()
    {
        root.SetActive(false);
    }

    public void ClearTexts()
    {
        nameText.text = "";
        descText.text = "";
    }
}