using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class OrbitingMoon : MonoBehaviour
{
    static readonly Vector2 FallbackOrbit = new Vector2(1.5f, 2.4f);
    static readonly Vector2 FallbackRadius = new Vector2(2f, 5f);

    PixelPlanet planet;
    OrbitingMoonSettings settings;
    SpriteRenderer sr;
    OrbitPath path;

    float phase, speed, radius;
    float tiltOffset, inclination;

    Color color;
    float moonRadius;
    int size;

    Texture2D tex;
    Color32[] pixels;

    public Color BodyColor => color;

    public void Init(PixelPlanet p, OrbitingMoonSettings s, System.Random rng)
    {
        planet = p;
        settings = s;
        sr = GetComponent<SpriteRenderer>();

        phase  = PlanetOrbit.Range(rng, 0f, 360f);
        speed  = PlanetOrbit.Range(rng, s.speed);
        if (s.allowRetrograde && rng.NextDouble() < 0.5) speed = -speed;
        radius = WeightedRange.Pick(s.orbitRadiusTiers, rng, FallbackOrbit);

        inclination = PlanetOrbit.Range(rng, s.inclination);
        tiltOffset  = PlanetOrbit.Range(rng, s.orbitTilt);

        color = PickColor(rng);

        moonRadius = Mathf.Max(0.5f, WeightedRange.Pick(s.radiusPixelsTiers, rng, FallbackRadius));
        size = Mathf.CeilToInt(moonRadius * 2f);

        tex = PlanetOrbit.CreateSprite(sr, planet, size, size);
        pixels = new Color32[size * size];

        SetCollider();

        var info = gameObject.AddComponent<CelestialInfo>();
        info.Roll(rng, s.descriptions);
        info.StatsProvider = BuildStats;

        path = gameObject.AddComponent<OrbitPath>();
        path.Setup(planet, settings, tiltOffset, inclination, radius, settings.pathColor);
    }

    string BuildStats()
    {
        if (planet == null) return "";

        int planetKm = CelestialInfo.PlanetRadiusKm(planet);
        int moonKm = Mathf.Max(10, Mathf.RoundToInt(moonRadius / (planet.resolution * 0.5f) * planetKm / 10f) * 10);
        int orbitKm = Mathf.RoundToInt(radius * planetKm / 10f) * 10;

        return string.Join("\n",
            InfoFormat.Line("radius", InfoFormat.Km(moonKm)),
            InfoFormat.Line("orbit", InfoFormat.Km(orbitKm)),
            InfoFormat.Line("inclination", InfoFormat.Num(Mathf.Abs(inclination)) + "°"),
            InfoFormat.Line("direction", speed < 0f ? "retrograde" : "prograde"));
    }

    void SetCollider()
    {
        CircleCollider2D collider = gameObject.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = size / sr.sprite.pixelsPerUnit;
    }

    Color PickColor(System.Random rng)
    {
        if (settings.colors != null && settings.colors.Length > 0)
            return settings.colors[rng.Next(settings.colors.Length)];

        float h = PlanetOrbit.Range(rng, 0f, 1f);
        float s = PlanetOrbit.Range(rng, 0.08f, 0.35f);
        float v = PlanetOrbit.Range(rng, 0.55f, 0.9f);
        return Color.HSVToRGB(h, s, v);
    }

    public void Tick()
    {
        if (tex == null || planet == null) return;

        Quaternion orbitRotation =
            Quaternion.Euler(0, 0, planet.axialTilt + tiltOffset) * Quaternion.Euler(inclination, 0, 0);

        float a = (phase + speed * planet.OrbitTime) * Mathf.Deg2Rad;
        Vector3 dir = orbitRotation * (new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * radius);

        PlanetOrbit.Sort(sr, planet, dir, settings.frontSortingOffset, settings.backSortingOffset);
        PlanetOrbit.Place(transform, planet, dir, size, size, out int gridX, out int gridY);

        Render(gridX, gridY);

        if (path != null) path.Tick();
    }

    void Render(int gridX, int gridY)
    {
        Vector3 light = planet.lightDir.normalized;
        float r = moonRadius;
        float center = size * 0.5f;
        var clear = new Color32(0, 0, 0, 0);

        for (int j = 0; j < size; j++)
        for (int i = 0; i < size; i++)
        {
            int idx = j * size + i;
            float dx = i + 0.5f - center;
            float dy = j + 0.5f - center;
            float d2 = dx * dx + dy * dy;

            if (d2 > r * r) { pixels[idx] = clear; continue; }

            Color c = color;
            if (settings.shaded)
            {
                Vector3 n = new Vector3(dx / r, dy / r, Mathf.Sqrt(r * r - d2) / r);
                float l = PlanetOrbit.WrapLight(n, light, planet.lightWrap);
                float dark = PlanetOrbit.Darkness(planet, l, gridX + i, gridY + j);
                c = Color.Lerp(color, planet.shadowColor, dark * planet.shadowStrength);
            }

            pixels[idx] = c;
        }

        tex.SetPixels32(pixels);
        tex.Apply(false);
    }

    void OnDestroy()
    {
        if (tex != null) Destroy(tex);
    }
}