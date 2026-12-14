using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoonListItem : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Image swatch;
    [SerializeField] private GameObject selectedMark;

    public Collider2D Target { get; private set; }

    public void Setup(string moonName, Color color, Collider2D target, Action onClick)
    {
        Target = target;

        if (label != null) label.text = moonName;
        if (swatch != null) swatch.color = color;

        button.onClick.AddListener(() => onClick());
        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        if (selectedMark != null) selectedMark.SetActive(selected);
    }
}