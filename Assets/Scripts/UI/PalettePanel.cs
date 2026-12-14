using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PalettePanel : MonoBehaviour
{
    [SerializeField] private PixelPlanet planet;
    [SerializeField] private RectTransform container;
    [SerializeField] private Vector2 swatchSize = new Vector2(20f, 20f);
    [SerializeField] private bool includeCloudAndShadow = true;
    [SerializeField] private TMP_Text hexLabel;
    [SerializeField] private float hexLabelSeconds = 1.5f;
    [SerializeField] private Vector2 swatchSelectionPadding = new Vector2(0.02f, 0.02f);

    void OnEnable()
    {
        planet.Generated += Rebuild;
        if (planet.IsGenerated) Rebuild();
    }

    void OnDisable()
    {
        planet.Generated -= Rebuild;
    }

    void Rebuild()
    {
        for (int i = container.childCount - 1; i >= 0; i--)
            Destroy(container.GetChild(i).gameObject);

        if (planet.palette != null)
            foreach (var c in planet.palette) AddSwatch(c);

        if (includeCloudAndShadow)
        {
            AddSwatch(planet.cloudColor);
            AddSwatch(planet.shadowColor);
        }
    }

    void AddSwatch(Color color)
    {
        var go = new GameObject("Swatch", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(container, false);

        var img = go.GetComponent<Image>();
        img.color = color;

        var rect = (RectTransform)go.transform;
        rect.sizeDelta = swatchSize;

        var le = go.GetComponent<LayoutElement>();
        le.preferredWidth = swatchSize.x;
        le.preferredHeight = swatchSize.y;

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;

        var selectable = go.AddComponent<SelectableUI>();
        selectable.padding = swatchSelectionPadding;

        string hex = "#" + ColorUtility.ToHtmlStringRGB(color);
        btn.onClick.AddListener(() => CopyHex(hex));

        TooltipTrigger.Attach(go, "click to copy " + hex);
    }

    void CopyHex(string hex)
    {
        GUIUtility.systemCopyBuffer = hex;

        if (hexLabel == null) return;

        StopAllCoroutines();
        StartCoroutine(ShowHex(hex));
    }

    IEnumerator ShowHex(string hex)
    {
        hexLabel.text = hex + " copied";
        yield return new WaitForSecondsRealtime(hexLabelSeconds);
        hexLabel.text = "";
    }
}