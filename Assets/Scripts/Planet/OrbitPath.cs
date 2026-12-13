using UnityEngine;

public class OrbitPath : MonoBehaviour
{
    PixelPlanet planet;
    OrbitingMoonSettings settings;
    Quaternion orbitRotation;
    float radius;
    int dotSize;

    GameObject container;
    SpriteRenderer[] dots;
    Vector3[] dirs;
    Texture2D tex;
    bool visible;

    public void Setup(PixelPlanet p, OrbitingMoonSettings s, Quaternion rot, float r, Color color)
    {
        planet = p;
        settings = s;
        orbitRotation = rot;
        radius = r;
        dotSize = Mathf.Max(1, s.pathDotSize);

        float ppu = p.resolution / p.diameterUnits;
        float circumference = 2f * Mathf.PI * r * ppu;
        int count = Mathf.Max(8, Mathf.RoundToInt(circumference / Mathf.Max(1f, s.pathDotSpacing)));

        container = new GameObject("Orbit Path");
        container.transform.SetParent(p.transform, false);

        dots = new SpriteRenderer[count];
        dirs = new Vector3[count];

        for (int i = 0; i < count; i++)
        {
            float a = i / (float)count * Mathf.PI * 2f;
            dirs[i] = orbitRotation * (new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * radius);

            var go = new GameObject("Dot " + i);
            go.transform.SetParent(container.transform, false);
            var sr = go.AddComponent<SpriteRenderer>();

            if (i == 0)
            {
                tex = PlanetOrbit.CreateSprite(sr, planet, dotSize, dotSize);

                var px = new Color32[dotSize * dotSize];
                Color32 c = color;
                for (int k = 0; k < px.Length; k++) px[k] = c;

                tex.SetPixels32(px);
                tex.Apply(false);
            }
            else
            {
                sr.sprite = dots[0].sprite;
            }

            dots[i] = sr;
        }

        container.SetActive(false);
    }

    public void SetVisible(bool value)
    {
        if (container == null || visible == value) return;
        visible = value;
        container.SetActive(value);
        if (value) Tick();
    }

    public void Tick()
    {
        if (!visible) return;

        for (int i = 0; i < dots.Length; i++)
        {
            PlanetOrbit.Sort(dots[i], planet, dirs[i], settings.frontSortingOffset, settings.backSortingOffset);
            PlanetOrbit.Place(dots[i].transform, planet, dirs[i], dotSize, dotSize, out _, out _);
        }
    }

    void OnDestroy()
    {
        if (container != null) Destroy(container);
        if (tex != null) Destroy(tex);
    }
}