using UnityEngine;

[DefaultExecutionOrder(100)]
public class StarField : MonoBehaviour
{
    [System.Serializable]
    public class Layer
    {
        [Range(0f, 1f)] public float parallax = 0.1f;
        public float density = 12f;
        [Min(1)] public int starSize = 1;
        [Range(0f, 1f)] public float brightness = 0.7f;
        [Range(0f, 1f)] public float twinkleChance = 0.12f;
        public Color tint = Color.white;
    }

    class Star
    {
        public SpriteRenderer sr;
        public Vector2 basePos;
        public float lum, accent, twinklePhase;
        public bool twinkles;
        public Color current, target;
    }

    class LayerState
    {
        public Layer cfg;
        public Star[] stars;
        public float fieldW, fieldH;
    }

    [SerializeField] private PixelPlanet planet;
    [SerializeField] private Camera cam;
    [SerializeField] private int seed = 1234;
    [SerializeField] private int orderBelowPlanet = 20;
    [SerializeField] private bool snapToPixelGrid = true;
    [SerializeField] private Layer[] layers =
    {
        new Layer { parallax = 0.04f, density = 22f, starSize = 1, brightness = 0.45f, twinkleChance = 0.10f, tint = Color.white },
        new Layer { parallax = 0.12f, density = 12f, starSize = 1, brightness = 0.70f, twinkleChance = 0.12f, tint = Color.white },
        new Layer { parallax = 0.30f, density = 5f,  starSize = 2, brightness = 0.95f, twinkleChance = 0.20f, tint = Color.white },
    };

    [SerializeField] private bool starsFollowPalette = true;
    [SerializeField] private Color starColor = new Color(0.9f, 0.92f, 1f);
    [SerializeField] private Color accentColor = new Color(1f, 0.8f, 0.6f);
    [SerializeField, Range(0f, 1f)] private float accentShare = 0.12f;

    [SerializeField] private bool tintCameraBackground = true;
    [SerializeField] private bool backgroundFollowsPalette = true;
    [SerializeField] private Color backgroundColor = new Color(0.03f, 0.03f, 0.06f);
    [SerializeField, Range(0f, 0.2f)] private float backgroundBrightness = 0.07f;

    [SerializeField] private float tintSmoothTime = 0.8f;

    [SerializeField] private float twinkleSpeed = 2.2f;

    LayerState[] states;
    Transform container;
    Texture2D tex;
    Sprite sprite;
    CameraController ctrl;

    float defaultSize, ppu;
    Color mainTint = Color.white, accentTint = Color.white, bgTarget = Color.black;
    float tintTimer;
    bool built, tintedOnce;

    void OnEnable()
    {
        planet.Generated += OnPaletteChanged;
    }

    void OnDisable()
    {
        planet.Generated -= OnPaletteChanged;
    }

    void Start()
    {
        if (cam == null) cam = Camera.main;
        ctrl = cam.GetComponent<CameraController>();

        defaultSize = (ctrl != null && ctrl.DefaultSize > 0f) ? ctrl.DefaultSize : cam.orthographicSize;
        float maxSize = (ctrl != null && ctrl.MaxSize > 0f) ? ctrl.MaxSize : cam.orthographicSize;
        ppu = planet.resolution / planet.diameterUnits;

        if (tintCameraBackground) cam.clearFlags = CameraClearFlags.SolidColor;

        Build(maxSize);
        built = true;

        if (planet.IsGenerated) ApplyPalette(true);
    }

    void OnDestroy()
    {
        if (sprite != null) Destroy(sprite);
        if (tex != null) Destroy(tex);
    }

    void OnValidate()
    {
        if (Application.isPlaying && built) ApplyPalette(true);
    }

    public void SetFixedColors(Color star, Color accent, Color background)
    {
        starsFollowPalette = false;
        backgroundFollowsPalette = false;
        starColor = star;
        accentColor = accent;
        backgroundColor = background;
        ApplyPalette(false);
    }

    public void FollowPalette()
    {
        starsFollowPalette = true;
        backgroundFollowsPalette = true;
        ApplyPalette(false);
    }

    void Build(float maxSize)
    {
        tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.SetPixel(0, 0, Color.white);
        tex.Apply(false);
        sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);

        container = new GameObject("Star Field").transform;
        container.SetParent(transform, false);

        var planetSr = planet.GetComponent<SpriteRenderer>();
        int baseOrder = planetSr.sortingOrder - orderBelowPlanet;

        states = new LayerState[layers.Length];

        for (int li = 0; li < layers.Length; li++)
        {
            var cfg = layers[li];
            var rng = new System.Random(seed + li * 101);

            float sMax = Mathf.Lerp(maxSize / defaultSize, 1f, cfg.parallax);
            float fieldH = 2f * maxSize / sMax * 1.08f;
            float fieldW = fieldH * 2.4f;
            int count = Mathf.Clamp(Mathf.RoundToInt(cfg.density * fieldW * fieldH / 100f), 0, 800);

            var stars = new Star[count];
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Star");
                go.transform.SetParent(container, false);

                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingLayerID = planetSr.sortingLayerID;
                sr.sortingOrder = baseOrder + li;

                stars[i] = new Star
                {
                    sr = sr,
                    basePos = new Vector2((float)rng.NextDouble() * fieldW, (float)rng.NextDouble() * fieldH),
                    lum = 0.6f + 0.4f * (float)rng.NextDouble(),
                    accent = (float)rng.NextDouble(),
                    twinklePhase = (float)rng.NextDouble() * Mathf.PI * 2f,
                    twinkles = rng.NextDouble() < cfg.twinkleChance
                };
            }

            states[li] = new LayerState { cfg = cfg, stars = stars, fieldW = fieldW, fieldH = fieldH };
        }
    }

    void OnPaletteChanged()
    {
        if (!built) return;
        ApplyPalette(!tintedOnce);
    }

    void ApplyPalette(bool instant)
    {
        var pal = planet.palette;
        bool hasPalette = pal != null && pal.Length > 0;

        tintedOnce = true;

        if (starsFollowPalette && hasPalette)
        {
            Color.RGBToHSV(pal[pal.Length - 1], out float h, out float s, out _);
            mainTint = Color.HSVToRGB(h, Mathf.Clamp(s * 0.35f, 0.05f, 0.3f), 1f);

            Color.RGBToHSV(pal[pal.Length / 2], out float h2, out float s2, out _);
            accentTint = Color.HSVToRGB(Mathf.Repeat(h2 + 0.05f, 1f), Mathf.Clamp(s2, 0.45f, 0.8f), 1f);
        }
        else
        {
            mainTint = starColor;
            accentTint = accentColor;
        }

        if (backgroundFollowsPalette && hasPalette)
        {
            Color.RGBToHSV(pal[0], out float h3, out float s3, out _);
            bgTarget = Color.HSVToRGB(h3, Mathf.Clamp(s3 * 0.6f, 0.15f, 0.5f), backgroundBrightness);
        }
        else
        {
            bgTarget = backgroundColor;
        }

        bgTarget.a = 1f;

        foreach (var st in states)
        {
            var tint = st.cfg.tint;

            foreach (var star in st.stars)
            {
                Color c = star.accent < accentShare ? accentTint : mainTint;
                c = new Color(c.r * tint.r, c.g * tint.g, c.b * tint.b, st.cfg.brightness * star.lum);
                star.target = c;

                if (instant)
                {
                    star.current = c;
                    star.sr.color = c;
                }
            }
        }

        if (instant)
        {
            if (tintCameraBackground) cam.backgroundColor = bgTarget;
            tintTimer = 0f;
        }
        else
        {
            tintTimer = tintSmoothTime * 5f;
        }
    }

    void LateUpdate()
    {
        if (!built) return;

        Vector2 camPos = cam.transform.position;
        float size = cam.orthographicSize;
        float pixel = 1f / ppu;

        bool tinting = tintTimer > 0f;
        float k = 0f;

        if (tinting)
        {
            k = 1f - Mathf.Exp(-Time.unscaledDeltaTime / Mathf.Max(0.01f, tintSmoothTime));
            tintTimer -= Time.unscaledDeltaTime;
            if (tintCameraBackground)
                cam.backgroundColor = Color.Lerp(cam.backgroundColor, bgTarget, k);
        }

        float time = Time.unscaledTime * twinkleSpeed;

        foreach (var st in states)
        {
            var cfg = st.cfg;

            float s = Mathf.Lerp(size / defaultSize, 1f, cfg.parallax);
            Vector2 shift = camPos * cfg.parallax;
            float scale = cfg.starSize * pixel * s;

            foreach (var star in st.stars)
            {
                float px = Wrap(star.basePos.x - shift.x, st.fieldW) - st.fieldW * 0.5f;
                float py = Wrap(star.basePos.y - shift.y, st.fieldH) - st.fieldH * 0.5f;
                Vector2 w = camPos + new Vector2(px, py) * s;

                if (snapToPixelGrid)
                    w = new Vector2(Mathf.Round(w.x * ppu) / ppu, Mathf.Round(w.y * ppu) / ppu);

                var t = star.sr.transform;
                t.position = new Vector3(w.x, w.y, 0f);
                t.localScale = new Vector3(scale, scale, 1f);

                if (tinting || star.twinkles)
                {
                    if (tinting) star.current = Color.Lerp(star.current, star.target, k);

                    Color c = star.current;
                    if (star.twinkles)
                        c.a *= 0.675f + 0.325f * Mathf.Sin(time + star.twinklePhase);

                    star.sr.color = c;
                }
            }
        }
    }

    static float Wrap(float v, float size) => v - Mathf.Floor(v / size) * size;
}