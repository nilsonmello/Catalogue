using System;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(SpriteRenderer))]
public class PixelPlanet : MonoBehaviour
{
    public int resolution = 64;
    public float diameterUnits = 4f;
    public float updatesPerSecond = 15f;

    public int seed = 0;
    public bool randomizeOnStart = true;
    public float terrainScale = 2.2f;
    public float cloudScale = 3.5f;
    [Range(0f, 1f)] public float cloudThreshold = 0.58f;
    public float rotationSpeed = 20f;
    public float cloudSpeedMultiplier = 1.6f;
    public float axialTilt = 15f;
    public Vector3 lightDir = new Vector3(0.7f, 0.5f, 0.4f);

    public Color[] palette;
    public Color cloudColor = Color.white;

    public Color shadowColor = new Color32(28, 20, 38, 255);
    public bool autoShadowColor = true;
    public int shadowSteps = 4;
    [Range(0f, 1f)] public float shadowStrength = 0.85f;
    [Range(0f, 1f)] public float cloudShadowStrength = 0.75f;
    [Range(0f, 1f)] public float lightWrap = 0.3f;
    public bool dither = true;
    [Range(0f, 1.5f)] public float ditherSpread = 1f;

    public Vector2 terrainScaleRange = new Vector2(1.5f, 3.5f);
    public Vector2 cloudThresholdRange = new Vector2(0.52f, 0.7f);
    public Vector2 rotationSpeedRange = new Vector2(8f, 35f);
    public Vector2 tiltRange = new Vector2(-30f, 30f);
    public Vector2Int paletteSizeRange = new Vector2Int(4, 7);

    public bool hasClouds = true;

    public event Action Generated;
    public event Action Rendered;

    public float Angle => angle;
    public bool IsGenerated => tex != null;

    Texture2D tex;
    Color32[] pixels;
    float angle, timer;
    Vector3 offset;

    void Start()
    {
        if (tex != null) return;
        if (randomizeOnStart) seed = Random.Range(0, 100000);
        Generate(seed);
    }

    public void Generate(int newSeed)
    {
        seed = newSeed;
        var rng = new System.Random(seed);
        offset = new Vector3((float)rng.NextDouble(), (float)rng.NextDouble(), (float)rng.NextDouble()) * 1000f;

        if (palette == null || palette.Length == 0)
            palette = new Color[] {
                new Color32(43,29,38,255), new Color32(92,58,60,255), new Color32(150,96,72,255),
                new Color32(201,143,96,255), new Color32(232,196,140,255)
            };

        if (autoShadowColor)
            shadowColor = MakeShadowColor(palette[0]);

        if (tex != null) Destroy(tex);

        tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        pixels = new Color32[resolution * resolution];

        GetComponent<SpriteRenderer>().sprite = Sprite.Create(
            tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution / diameterUnits);

        Render();
        Generated?.Invoke();
    }

    void OnDestroy()
    {
        if (tex != null) Destroy(tex);
    }

    void Update()
    {
        angle += rotationSpeed * Time.deltaTime;
        timer += Time.deltaTime;
        if (timer >= 1f / updatesPerSecond) { timer = 0; Render(); }
    }

    public void GenerateSystem()
    {
        terrainScale   = Random.Range(terrainScaleRange.x, terrainScaleRange.y);
        cloudThreshold = Random.Range(cloudThresholdRange.x, cloudThresholdRange.y);
        rotationSpeed  = Random.Range(rotationSpeedRange.x, rotationSpeedRange.y) * (Random.value < 0.5f ? 1f : -1f);
        axialTilt      = Random.Range(tiltRange.x, tiltRange.y);
        cloudSpeedMultiplier = Random.Range(1.2f, 2f);

        lightDir = new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(0.1f, 0.8f), Random.Range(0.25f, 0.6f));

        palette = RandomPalette(Random.Range(paletteSizeRange.x, paletteSizeRange.y));
        cloudColor = Random.value < 0.8f ? Color.white : Color.HSVToRGB(Random.value, 0.15f, 1f);

        angle = 0f;
        Generate(Random.Range(0, 100000));
    }

    static Color[] RandomPalette(int size, float satScale = 1f)
    {
        float hue = Random.value;
        float hueShift = Random.Range(0.02f, 0.1f) * (Random.value < 0.5f ? 1f : -1f);
        float sat = Random.Range(0.35f, 0.85f) * satScale;

        var p = new Color[size];
        for (int i = 0; i < size; i++)
        {
            float t = i / (float)(size - 1);
            float h = Mathf.Repeat(hue + hueShift * t, 1f);
            float s = Mathf.Lerp(sat + 0.1f, sat - 0.2f, t);
            float v = Mathf.Lerp(0.18f, 0.95f, t);
            p[i] = Color.HSVToRGB(h, Mathf.Clamp01(s), v);
        }
        return p;
    }

    static Color MakeShadowColor(Color darkest)
    {
        Color.RGBToHSV(darkest, out float h, out float s, out float v);
        float shadowHue = Mathf.LerpAngle(h * 360f, 270f, 0.5f) / 360f;
        return Color.HSVToRGB(Mathf.Repeat(shadowHue, 1f), Mathf.Clamp01(s * 0.8f + 0.1f), v * 0.6f);
    }

    void Render()
    {
        Vector3 light = lightDir.normalized;
        Quaternion tilt = Quaternion.Euler(0, 0, axialTilt);
        Quaternion rotTerrain = tilt * Quaternion.Euler(0, angle, 0);
        Quaternion rotClouds  = tilt * Quaternion.Euler(0, angle * cloudSpeedMultiplier, 0);
        int steps = Mathf.Max(1, shadowSteps);

        for (int y = 0; y < resolution; y++)
        for (int x = 0; x < resolution; x++)
        {
            float u = (x + 0.5f) / resolution * 2f - 1f;
            float v = (y + 0.5f) / resolution * 2f - 1f;
            float r2 = u * u + v * v;
            int i = y * resolution + x;

            if (r2 > 1f) { pixels[i] = new Color32(0, 0, 0, 0); continue; }

            var n = new Vector3(u, v, Mathf.Sqrt(1f - r2));

            Vector3 pt = Quaternion.Inverse(rotTerrain) * n;
            float h = PixelNoise.FBM(pt * terrainScale + offset);
            int idx = Mathf.Clamp((int)(h * palette.Length), 0, palette.Length - 1);
            Color c = palette[idx];

            float d = Vector3.Dot(n, light);
            float l = Mathf.Clamp01((d + lightWrap) / (1f + lightWrap));
            float t = l * steps;
            if (dither) t += (PixelNoise.Bayer(x, y) - 0.5f) * ditherSpread;
            int shade = Mathf.Clamp(Mathf.RoundToInt(t), 0, steps);
            float dark = 1f - shade / (float)steps;

            c = Color.Lerp(c, shadowColor, dark * shadowStrength);

            if (hasClouds)
            {
                Vector3 pc = Quaternion.Inverse(rotClouds) * n;
                float cl = PixelNoise.FBM(pc * cloudScale + offset + Vector3.one * 50f);
                if (cl > cloudThreshold)
                    c = Color.Lerp(cloudColor, shadowColor, dark * cloudShadowStrength);
            }

            pixels[i] = c;
        }
        tex.SetPixels32(pixels);
        tex.Apply(false);

        Rendered?.Invoke();
    }
}