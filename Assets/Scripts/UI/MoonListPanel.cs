using System.Collections.Generic;
using UnityEngine;

public class MoonListPanel : MonoBehaviour
{
    [SerializeField] private OrbitingMoonSpawner spawner;
    [SerializeField] private ColliderCheck selector;
    [SerializeField] private MoonListItem itemPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject emptyLabel;

    readonly List<MoonListItem> items = new List<MoonListItem>();

    void OnEnable()
    {
        spawner.Respawned += Rebuild;
        selector.SelectionChanged += OnSelectionChanged;
        Rebuild();
    }

    void OnDisable()
    {
        spawner.Respawned -= Rebuild;
        selector.SelectionChanged -= OnSelectionChanged;
    }

    void Rebuild()
    {
        foreach (var item in items)
            if (item != null) Destroy(item.gameObject);
        items.Clear();

        var moons = spawner.Moons;
        for (int i = 0; i < moons.Count; i++)
        {
            var moon = moons[i];
            if (moon == null) continue;

            var info = moon.GetComponent<CelestialInfo>();
            var col = moon.GetComponent<Collider2D>();
            if (info == null || col == null) continue;

            var item = Instantiate(itemPrefab, content);
            item.Setup(info.DisplayName, moon.BodyColor, col, () => selector.SelectCollider(col));
            TooltipTrigger.Attach(item.gameObject, "click to follow this moon");
            items.Add(item);
        }

        if (emptyLabel != null) emptyLabel.SetActive(items.Count == 0);

        OnSelectionChanged(selector.SelectedCollider);
    }

    void OnSelectionChanged(Collider2D selected)
    {
        foreach (var item in items)
            if (item != null) item.SetSelected(selected != null && item.Target == selected);
    }
}