using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AsteroidColorPanel : MonoBehaviour
{
    [SerializeField] private AsteroidRingSpawner spawner;

    [SerializeField] private RectTransform ringTabs;
    [SerializeField] private Button ringTabPrefab;
    [SerializeField] private string tabFormat = "Ring {0}";
    [SerializeField] private Color tabTextColor = new Color32(0x9e, 0x90, 0xb5, 255);
    [SerializeField] private Color selectedTabTextColor = new Color32(0xf5, 0xf5, 0xf7, 255);
    [SerializeField] private Toggle applyToAll;
    [SerializeField] private GameObject controlsRoot;
    [SerializeField] private GameObject noRingsLabel;

    [SerializeField] private RectTransform container;
    [SerializeField] private Vector2 swatchSize = new Vector2(20f, 20f);
    [SerializeField] private Color[] presets =
    {
        new Color32(0x8a, 0x7f, 0x8c, 255),
        new Color32(0x7d, 0x6e, 0x66, 255),
        new Color32(0x9a, 0x88, 0x78, 255), 
        new Color32(0xb8, 0xc4, 0xd6, 255),
        new Color32(0x8c, 0x5a, 0x4a, 255),
        new Color32(0x6b, 0x8a, 0x7a, 255),
    };

    [SerializeField] private Button resetButton;
    [SerializeField] private Slider hueSlider;
    [SerializeField] private Slider saturationSlider;
    [SerializeField] private Slider valueSlider;

    readonly List<Button> tabs = new List<Button>();
    int selected;

    void Awake()
    {
        BuildSwatches();

        if (resetButton != null) resetButton.onClick.AddListener(ResetSelected);

        SetupSlider(hueSlider);
        SetupSlider(saturationSlider);
        SetupSlider(valueSlider);
    }

    void OnEnable()
    {
        spawner.RingsChanged += RebuildTabs;
        RebuildTabs();
    }

    void OnDisable()
    {
        spawner.RingsChanged -= RebuildTabs;
    }

    void RebuildTabs()
    {
        foreach (var t in tabs)
            if (t != null) Destroy(t.gameObject);
        tabs.Clear();

        int count = spawner.RingCount;

        if (controlsRoot != null) controlsRoot.SetActive(count > 0);
        if (noRingsLabel != null) noRingsLabel.SetActive(count == 0);

        selected = Mathf.Clamp(selected, 0, Mathf.Max(0, count - 1));

        if (ringTabs != null && ringTabPrefab != null)
        {
            for (int i = 0; i < count; i++)
            {
                int index = i;
                var tab = Instantiate(ringTabPrefab, ringTabs);
                tab.name = "Ring Tab " + (i + 1);

                var label = tab.GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = string.Format(tabFormat, i + 1);

                tab.onClick.AddListener(() => Select(index));
                tabs.Add(tab);
            }
        }

        RefreshTabs();
        SyncSliders();

        foreach (var t in tabs)
            TooltipTrigger.Attach(t.gameObject, "pick which ring to recolor");
    }

    void Select(int index)
    {
        selected = index;
        RefreshTabs();
        SyncSliders();
    }

    void RefreshTabs()
    {
        for (int i = 0; i < tabs.Count; i++)
        {
            var img = tabs[i].GetComponent<Image>();
            if (img != null)
            {
                Color c = spawner.GetColor(i);
                c.a = 1f;
                img.color = c;
            }

            var label = tabs[i].GetComponentInChildren<TMP_Text>();
            if (label != null) label.color = i == selected ? selectedTabTextColor : tabTextColor;
        }
    }

    bool AllMode => applyToAll != null && applyToAll.isOn;

    void ApplyColor(Color color, bool syncSliders)
    {
        if (spawner.RingCount == 0) return;

        if (AllMode) spawner.SetAllColors(color);
        else spawner.SetColor(selected, color);

        RefreshTabs();
        if (syncSliders) SyncSliders();
    }

    void ResetSelected()
    {
        if (AllMode) spawner.ClearAllColors();
        else spawner.ClearColor(selected);

        RefreshTabs();
        SyncSliders();
    }

    void BuildSwatches()
    {
        if (container == null) return;

        foreach (var color in presets)
        {
            var go = new GameObject("Ring Swatch", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(container, false);

            var img = go.GetComponent<Image>();
            img.color = new Color(color.r, color.g, color.b, 1f);

            ((RectTransform)go.transform).sizeDelta = swatchSize;

            var le = go.GetComponent<LayoutElement>();
            le.preferredWidth = swatchSize.x;
            le.preferredHeight = swatchSize.y;

            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.None;

            var picked = color;
            btn.onClick.AddListener(() => ApplyColor(picked, true));

            TooltipTrigger.Attach(go, "recolor the ring");
        }
    }

    void SetupSlider(Slider s)
    {
        if (s == null) return;

        s.minValue = 0f;
        s.maxValue = 1f;
        s.onValueChanged.AddListener(_ => ApplySliders());
    }

    void ApplySliders()
    {
        if (hueSlider == null || saturationSlider == null || valueSlider == null) return;

        ApplyColor(Color.HSVToRGB(hueSlider.value, saturationSlider.value, valueSlider.value), false);
    }

    void SyncSliders()
    {
        if (hueSlider == null || saturationSlider == null || valueSlider == null) return;
        if (spawner.RingCount == 0) return;

        Color.RGBToHSV(spawner.GetColor(selected), out float h, out float s, out float v);
        hueSlider.SetValueWithoutNotify(h);
        saturationSlider.SetValueWithoutNotify(s);
        valueSlider.SetValueWithoutNotify(v);
    }
}