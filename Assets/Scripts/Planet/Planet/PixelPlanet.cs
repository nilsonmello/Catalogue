using System;
using UnityEngine;
using Random = UnityEngine.Random;

public enum PlanetPart { Terrain, Palette, Clouds, Motion, Moons }

[RequireComponent(typeof(SpriteRenderer))]
public class PixelPlanet : MonoBehaviour
{
    const int PartCount = 5;
    const int SeedMax = 100000;

    public int resolution = 64;
    public float diameterUnits = 4f;
    public float updatesPerSecond = 15f;

    public int seed = 0;
    public bool randomizeOnStart = true;
    public float terrainScale = 2.2f;
    public float cloudScale = 3.5f;
    [Range(0f, 1f)] public float cloudThreshold = 0.58f;

    public float rotationSpeed = 20f;
    public float targetRotationSpeed = 20f;
    [SerializeField] private float rotationSmoothTime = 0.6f;

    [Range(0f, 1f)] public float orbitRotationInfluence = 1f;
    public float orbitReferenceSpeed = 20f;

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

    public event Action CodeChanged;

    public Func<string> ExtraCodeWriter;
    public Action<string> ExtraCodeReader;

    public void NotifyCodeChanged() => CodeChanged?.Invoke();

    public float Angle => angle;
    public float OrbitTime => orbitTime;
    public bool IsGenerated => tex != null;

    readonly int[] seeds = new int[PartCount];
    readonly bool[] locked = new bool[PartCount];

    public int TerrainSeed => seeds[(int)PlanetPart.Terrain];
    public int PaletteSeed => seeds[(int)PlanetPart.Palette];
    public int CloudSeed   => seeds[(int)PlanetPart.Clouds];
    public int MoonSeed    => seeds[(int)PlanetPart.Moons];

    public int IdentitySeed => unchecked(TerrainSeed * 100003 + PaletteSeed);

    public string WorldCode
    {
        get
        {
            string code = string.Join("-", seeds);
            string extra = ExtraCodeWriter?.Invoke();
            return string.IsNullOrEmpty(extra) ? code : code + "+" + extra;
        }
    }

    Texture2D tex;
    Color32[] pixels;
    float angle, timer, orbitTime, rotationVelocity;
    Vector3 offset;

    void Start()
    {
        if (tex != null) return;

        if (randomizeOnStart) GenerateSystem();
        else ApplySingleSeed(seed);
    }

    void OnDestroy()
    {
        if (tex != null) Destroy(tex);
    }

    void Update()
    {
        rotationSpeed = Mathf.SmoothDamp(rotationSpeed, targetRotationSpeed, ref rotationVelocity, rotationSmoothTime);
        angle += rotationSpeed * Time.deltaTime;

        float follow = Mathf.Abs(rotationSpeed) / Mathf.Max(0.01f, orbitReferenceSpeed);
        orbitTime += Time.deltaTime * Mathf.Lerp(1f, follow, orbitRotationInfluence);

        timer += Time.deltaTime;
        if (timer >= 1f / updatesPerSecond) { timer = 0; Render(); }
    }

    public bool IsLocked(PlanetPart part) => locked[(int)part];
    public void SetLocked(PlanetPart part, bool value) => locked[(int)part] = value;

    public void GenerateSystem()
    {
        bool first = tex == null;
        var dirty = new bool[PartCount];

        for (int i = 0; i < PartCount; i++)
        {
            dirty[i] = first || !locked[i];
            if (dirty[i]) seeds[i] = Random.Range(0, SeedMax);
        }

        Rebuild(dirty);
    }

    public void RerollPart(PlanetPart part)
    {
        var dirty = new bool[PartCount];
        dirty[(int)part] = true;
        seeds[(int)part] = Random.Range(0, SeedMax);

        Rebuild(dirty);
    }

    public bool TryApplyCode(string code)
    {
        if (string.IsNullOrEmpty(code)) return false;

        string extra = null;
        int cut = code.IndexOf('+');
        if (cut >= 0)
        {
            extra = code.Substring(cut + 1);
            code = code.Substring(0, cut);
        }

        const long Mod = 2147483647;

        var runs = new int[PartCount];
        int runCount = 0;
        long current = 0;
        bool inRun = false;

        for (int i = 0; i <= code.Length; i++)
        {
            char c = i < code.Length ? code[i] : ' ';

            if (c >= '0' && c <= '9')
            {
                current = (current * 10 + (c - '0')) % Mod;
                inRun = true;
            }
            else if (inRun)
            {
                if (runCount >= PartCount) return false;
                runs[runCount++] = (int)current;
                current = 0;
                inRun = false;
            }
        }

        if (runCount == 1)
        {
            ExtraCodeReader?.Invoke(extra);
            ApplySingleSeed(runs[0]);
            return true;
        }

        if (runCount != PartCount) return false;

        for (int i = 0; i < PartCount; i++)
            seeds[i] = runs[i] % SeedMax;

        ExtraCodeReader?.Invoke(extra);
        Rebuild(AllDirty());
        return true;
    }

    public void Generate(int newSeed) => ApplySingleSeed(newSeed);

    public void RefreshSatellites() => Generated?.Invoke();

    static bool[] AllDirty()
    {
        var d = new bool[PartCount];
        for (int i = 0; i < PartCount; i++) d[i] = true;
        return d;
    }

    void ApplySingleSeed(int s)
    {
        var rng = new System.Random(s);
        for (int i = 0; i < PartCount; i++) seeds[i] = rng.Next(SeedMax);
        Rebuild(AllDirty());
    }

    void Rebuild(bool[] dirty)
    {
        if (tex == null) dirty = AllDirty();

        if (dirty[(int)PlanetPart.Terrain]) RollTerrain();
        if (dirty[(int)PlanetPart.Palette]) RollPalette();
        if (dirty[(int)PlanetPart.Clouds])  RollClouds();
        if (dirty[(int)PlanetPart.Motion])  RollMotion();

        seed = TerrainSeed;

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

    void RollTerrain()
    {
        var rng = new System.Random(seeds[(int)PlanetPart.Terrain]);
        terrainScale = PlanetOrbit.Range(rng, terrainScaleRange);
        offset = new Vector3((float)rng.NextDouble(), (float)rng.NextDouble(), (float)rng.NextDouble()) * 1000f;
    }

    void RollPalette()
    {
        var rng = new System.Random(seeds[(int)PlanetPart.Palette]);
        palette = RandomPalette(rng, rng.Next(paletteSizeRange.x, paletteSizeRange.y));
        cloudColor = rng.NextDouble() < 0.8 ? Color.white : Color.HSVToRGB((float)rng.NextDouble(), 0.15f, 1f);
    }

    void RollClouds()
    {
        var rng = new System.Random(seeds[(int)PlanetPart.Clouds]);
        cloudThreshold = PlanetOrbit.Range(rng, cloudThresholdRange);
        cloudSpeedMultiplier = PlanetOrbit.Range(rng, 1.2f, 2f);
    }

    void RollMotion()
    {
        var rng = new System.Random(seeds[(int)PlanetPart.Motion]);
        rotationSpeed = PlanetOrbit.Range(rng, rotationSpeedRange) * (rng.NextDouble() < 0.5 ? 1f : -1f);
        targetRotationSpeed = rotationSpeed;
        rotationVelocity = 0f;

        axialTilt = PlanetOrbit.Range(rng, tiltRange);
        lightDir = new Vector3(
            PlanetOrbit.Range(rng, -0.8f, 0.8f),
            PlanetOrbit.Range(rng, 0.1f, 0.8f),
            PlanetOrbit.Range(rng, 0.25f, 0.6f));
    }

    static Color[] RandomPalette(System.Random rng, int size, float satScale = 1f)
    {
        float hue = (float)rng.NextDouble();
        float hueShift = PlanetOrbit.Range(rng, 0.02f, 0.1f) * (rng.NextDouble() < 0.5 ? 1f : -1f);
        float sat = PlanetOrbit.Range(rng, 0.35f, 0.85f) * satScale;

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