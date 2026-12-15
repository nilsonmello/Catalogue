using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AsteroidRing : MonoBehaviour
{
    struct Asteroid
    {
        public float phase, speed, radius, y, size, seed, shade;
    }

    static readonly Vector2 FallbackInner = new Vector2(1.4f, 2.2f);
    static readonly Vector2 FallbackWidth = new Vector2(0.2f, 0.7f);
    static readonly Vector2 FallbackSize = new Vector2(0.5f, 2f);

    PixelPlanet planet;
    AsteroidRingSettings settings;
    SpriteRenderer backSr, frontSr;

    float tiltOffset, inclination;
    float inner, outer;
    float direction = 1f;

    Asteroid[] asteroids;
    Color baseColor, generatedColor;

    int size;
    int gridX, gridY;

    Texture2D backTex, frontTex;
    Color32[] back, front;
    float[] zbuf;

    public float OuterRadius => outer;
    public Color BaseColor => baseColor;

    public void SetBaseColor(Color c) => baseColor = new Color(c.r, c.g, c.b, 1f);

    public void ResetBaseColor() => baseColor = generatedColor;

    public void Init(PixelPlanet p, AsteroidRingSettings s, System.Random rng, float incl, float tilt, float innerOverride)
    {
        planet = p;
        settings = s;
        backSr = GetComponent<SpriteRenderer>();

        tiltOffset = tilt;
        inclination = incl;

        inner = innerOverride > 0f ? innerOverride : WeightedRange.Pick(s.innerRadiusTiers, rng, FallbackInner);
        inner = Mathf.Max(1.1f, inner);
        float width = Mathf.Max(0.05f, WeightedRange.Pick(s.widthTiers, rng, FallbackWidth));
        outer = inner + width;

        if (s.allowRetrograde && rng.NextDouble() < 0.5) direction = -1f;

        BuildAsteroids(rng, width);

        float half = planet.resolution * 0.5f;
        size = 2 * Mathf.CeilToInt(outer * half + 4f);

        backTex = PlanetOrbit.CreateSprite(backSr, planet, size, size);

        var frontGo = new GameObject("Front");
        frontGo.transform.SetParent(transform, false);
        frontSr = frontGo.AddComponent<SpriteRenderer>();
        frontTex = PlanetOrbit.CreateSprite(frontSr, planet, size, size);

        int baseOrder = planet.GetComponent<SpriteRenderer>().sortingOrder;
        backSr.sortingOrder  = baseOrder + s.backSortingOffset;
        frontSr.sortingOrder = baseOrder + s.frontSortingOffset;

        PlanetOrbit.Place(transform, planet, Vector3.zero, size, size, out gridX, out gridY);

        back = new Color32[size * size];
        front = new Color32[size * size];
        zbuf = new float[size * size];
    }

    void BuildAsteroids(System.Random rng, float width)
    {
        float density = PlanetOrbit.Range(rng, settings.density);
        int count = Mathf.Clamp(Mathf.RoundToInt(density * width), 10, Mathf.Max(10, settings.maxPerBelt));

        float baseSpeed = PlanetOrbit.Range(rng, settings.speed);
        float thickness = PlanetOrbit.Range(rng, settings.thickness);

        Color picked = PickBaseColor(rng);
        generatedColor = new Color(picked.r, picked.g, picked.b, 1f);
        baseColor = generatedColor;

        asteroids = new Asteroid[count];
        for (int k = 0; k < count; k++)
        {
            float r = inner + width * (float)rng.NextDouble();

            float spd = baseSpeed;
            if (settings.keplerian) spd *= Mathf.Pow(inner / r, 1.5f);

            float f = 1f + PlanetOrbit.Range(rng, -settings.brightnessJitter, settings.brightnessJitter);

            asteroids[k] = new Asteroid
            {
                phase  = PlanetOrbit.Range(rng, 0f, 360f),
                speed  = spd,
                radius = r,
                y      = PlanetOrbit.Range(rng, -1f, 1f) * thickness,
                size   = Mathf.Max(0.5f, WeightedRange.Pick(settings.radiusPixelsTiers, rng, FallbackSize)),
                seed   = PlanetOrbit.Range(rng, 0f, 1000f),
                shade  = f
            };
        }
    }

    Color PickBaseColor(System.Random rng)
    {
        if (settings.colors != null && settings.colors.Length > 0)
            return settings.colors[rng.Next(settings.colors.Length)];

        float h = PlanetOrbit.Range(rng, 0.04f, 0.12f);
        float s = PlanetOrbit.Range(rng, 0.05f, 0.3f);
        float v = PlanetOrbit.Range(rng, 0.5f, 0.8f);
        return Color.HSVToRGB(h, s, v);
    }

    public void Tick()
    {
        if (backTex == null || planet == null) return;

        Array.Clear(back, 0, back.Length);
        Array.Clear(front, 0, front.Length);
        for (int i = 0; i < zbuf.Length; i++) zbuf[i] = float.MinValue;

        Quaternion rotation =
            Quaternion.Euler(0, 0, planet.axialTilt + tiltOffset) * Quaternion.Euler(inclination, 0, 0);

        float half = planet.resolution * 0.5f;
        int halfI = Mathf.RoundToInt(half);
        Vector3 light = planet.lightDir.normalized;
        float t = planet.OrbitTime * direction;

        for (int k = 0; k < asteroids.Length; k++)
        {
            ref Asteroid ast = ref asteroids[k];
            float ang = (ast.phase + ast.speed * t) * Mathf.Deg2Rad;
            Vector3 dir = rotation * new Vector3(Mathf.Sin(ang) * ast.radius, ast.y, Mathf.Cos(ang) * ast.radius);
            Draw(ref ast, dir, light, half, halfI);
        }

        backTex.SetPixels32(back);
        backTex.Apply(false);
        frontTex.SetPixels32(front);
        frontTex.Apply(false);
    }

    void Draw(ref Asteroid ast, Vector3 dir, Vector3 light, float half, int halfI)
    {
        float r = ast.size;
        int s = Mathf.CeilToInt(r * 2f);

        int gl = Mathf.RoundToInt(dir.x * half - s * 0.5f) + halfI;
        int gb = Mathf.RoundToInt(dir.y * half - s * 0.5f) + halfI;
        int i0 = gl - gridX;
        int j0 = gb - gridY;

        Color32[] layer = dir.z >= 0f ? front : back;

        Color tint = new Color(
            Mathf.Clamp01(baseColor.r * ast.shade),
            Mathf.Clamp01(baseColor.g * ast.shade),
            Mathf.Clamp01(baseColor.b * ast.shade),
            1f);

        float shadowL = 1f;
        if (settings.planetShadow)
        {
            float sd = Vector3.Dot(dir, light);
            if (sd < 0f)
            {
                float perp = (dir - sd * light).magnitude;
                shadowL = Mathf.Clamp01((perp - 1f) / Mathf.Max(0.001f, settings.shadowSoftness));
            }
        }

        float irr = settings.irregularity;

        for (int j = 0; j < s; j++)
        for (int i = 0; i < s; i++)
        {
            int ti = i0 + i, tj = j0 + j;
            if (ti < 0 || tj < 0 || ti >= size || tj >= size) continue;

            float dx = i + 0.5f - s * 0.5f;
            float dy = j + 0.5f - s * 0.5f;
            float d2 = dx * dx + dy * dy;

            float re = r;
            if (irr > 0f && r >= 1f)
                re = r * (1f - irr * 0.5f * PixelNoise.Noise(new Vector3(dx * 0.8f + ast.seed, dy * 0.8f, ast.seed * 0.5f)));

            if (d2 > re * re) continue;

            int idx = tj * size + ti;
            if (dir.z <= zbuf[idx]) continue;

            Vector3 n = new Vector3(dx / re, dy / re, Mathf.Sqrt(Mathf.Max(0f, re * re - d2)) / re);
            float l = PlanetOrbit.WrapLight(n, light, planet.lightWrap) * shadowL;
            float dark = PlanetOrbit.Darkness(planet, l, gl + i, gb + j);

            layer[idx] = Color.Lerp(tint, planet.shadowColor, dark * planet.shadowStrength);
            zbuf[idx] = dir.z;
        }
    }

    void OnDestroy()
    {
        if (backTex != null) Destroy(backTex);
        if (frontTex != null) Destroy(frontTex);
    }
}