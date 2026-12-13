using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class OrbitingCloud : MonoBehaviour
{
    struct Circle { public Vector2 c; public float r; }

    const float SurfaceWeight = 0.6f;

    PixelPlanet planet;
    OrbitingCloudSettings settings;
    SpriteRenderer sr;

    float latitude, phase, speedFactor, radius;

    Circle[] circles;
    int w, h;

    Texture2D tex;
    Color32[] pixels;

    public void Init(PixelPlanet p, OrbitingCloudSettings s, System.Random rng)
    {
        planet = p;
        settings = s;
        sr = GetComponent<SpriteRenderer>();

        latitude    = PlanetOrbit.Range(rng, s.latitude);
        phase       = PlanetOrbit.Range(rng, 0f, 360f);
        speedFactor = PlanetOrbit.Range(rng, s.speedFactor);
        radius      = PlanetOrbit.Range(rng, s.orbitRadius);

        BuildShape(rng);

        tex = PlanetOrbit.CreateSprite(sr, planet, w, h);
        pixels = new Color32[w * h];
    }

    void BuildShape(System.Random rng)
    {
        float mainR = Mathf.Max(0.5f, PlanetOrbit.Range(rng, settings.radiusPixels));

        int count = 1;
        if (rng.NextDouble() < settings.groupChance)
            count = Mathf.Max(2, rng.Next(settings.groupSize.x, settings.groupSize.y + 1));

        circles = new Circle[count];
        circles[0] = new Circle { c = Vector2.zero, r = mainR };

        float baseAngle = PlanetOrbit.Range(rng, 0f, Mathf.PI * 2f);
        for (int k = 1; k < count; k++)
        {
            float r = Mathf.Max(0.5f, mainR * PlanetOrbit.Range(rng, settings.groupRadiusScale));
            float a = baseAngle + (k - 1) * (Mathf.PI * 2f / (count - 1)) + PlanetOrbit.Range(rng, -0.5f, 0.5f);
            float dist = mainR * PlanetOrbit.Range(rng, settings.groupSpread);
            Vector2 offset = new Vector2(Mathf.Cos(a), Mathf.Sin(a) * settings.groupVerticalSpread) * dist;
            circles[k] = new Circle { c = offset, r = r };
        }

        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);
        foreach (var c in circles)
        {
            min = Vector2.Min(min, c.c - Vector2.one * c.r);
            max = Vector2.Max(max, c.c + Vector2.one * c.r);
        }

        w = Mathf.Max(1, Mathf.CeilToInt(max.x - min.x));
        h = Mathf.Max(1, Mathf.CeilToInt(max.y - min.y));

        for (int k = 0; k < circles.Length; k++)
            circles[k].c -= min;
    }

    public void Tick()
    {
        if (tex == null || planet == null) return;

        float lon = (phase + planet.Angle * speedFactor) * Mathf.Deg2Rad;
        float lat = latitude * Mathf.Deg2Rad;
        Vector3 local = new Vector3(Mathf.Cos(lat) * Mathf.Sin(lon), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Cos(lon)) * radius;
        Vector3 dir = Quaternion.Euler(0, 0, planet.axialTilt) * local;

        PlanetOrbit.Sort(sr, planet, dir, settings.frontSortingOffset, settings.backSortingOffset);
        PlanetOrbit.Place(transform, planet, dir, w, h, out int gridX, out int gridY);

        Vector3 light = planet.lightDir.normalized;
        Vector3 surfaceNormal = dir.normalized;
        float eclipse = PlanetOrbit.PlanetShadow(dir, light);

        Render(light, surfaceNormal, eclipse, gridX, gridY);
    }

    void Render(Vector3 light, Vector3 surfaceNormal, float eclipse, int gridX, int gridY)
    {
        var clear = new Color32(0, 0, 0, 0);

        for (int j = 0; j < h; j++)
        for (int i = 0; i < w; i++)
        {
            int idx = j * w + i;
            float x = i + 0.5f, y = j + 0.5f;

            float bestZ = -1f;
            Vector3 n = Vector3.zero;
            for (int k = 0; k < circles.Length; k++)
            {
                float dx = x - circles[k].c.x, dy = y - circles[k].c.y, r = circles[k].r;
                float d2 = dx * dx + dy * dy;
                if (d2 > r * r) continue;
                float z = Mathf.Sqrt(r * r - d2);
                if (z > bestZ) { bestZ = z; n = new Vector3(dx / r, dy / r, z / r); }
            }

            if (bestZ < 0f) { pixels[idx] = clear; continue; }

            Vector3 combined = Vector3.Lerp(n, surfaceNormal, SurfaceWeight).normalized;

            float l = PlanetOrbit.WrapLight(combined, light, planet.lightWrap) * (1f - eclipse);
            float dark = PlanetOrbit.Darkness(planet, l, gridX + i, gridY + j);
            pixels[idx] = Color.Lerp(planet.cloudColor, planet.shadowColor, dark * planet.cloudShadowStrength);
        }

        tex.SetPixels32(pixels);
        tex.Apply(false);
    }

    void OnDestroy()
    {
        if (tex != null) Destroy(tex);
    }
}