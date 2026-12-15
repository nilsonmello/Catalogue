using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

[RequireComponent(typeof(PixelPlanet))]
public class AsteroidRingSpawner : MonoBehaviour
{
    public AsteroidRingSettings settings;
    public int seedOffset = 5151;

    [SerializeField] private bool keepColorsOnNewPlanet = true;

    public event System.Action RingsChanged;

    PixelPlanet planet;
    readonly List<AsteroidRing> belts = new List<AsteroidRing>();

    readonly List<Color> pickedColors = new List<Color>();
    readonly List<bool> hasPicked = new List<bool>();

    bool skipClearOnce;

    public int RingCount => belts.Count;

    void Awake()
    {
        planet = GetComponent<PixelPlanet>();
    }

    void OnEnable()
    {
        planet.Generated += Respawn;
        planet.Rendered += Tick;

        planet.ExtraCodeWriter = WriteColorCode;
        planet.ExtraCodeReader = ReadColorCode;
    }

    void OnDisable()
    {
        planet.Generated -= Respawn;
        planet.Rendered -= Tick;

        if (planet.ExtraCodeWriter == (System.Func<string>)WriteColorCode) planet.ExtraCodeWriter = null;
        if (planet.ExtraCodeReader == (System.Action<string>)ReadColorCode) planet.ExtraCodeReader = null;
    }

    void Start()
    {
        if (belts.Count == 0 && planet.IsGenerated) Respawn();
    }

    public Color GetColor(int index)
    {
        if (index >= 0 && index < belts.Count && belts[index] != null)
            return belts[index].BaseColor;
        return Color.white;
    }

    public bool HasCustomColor(int index)
    {
        return index >= 0 && index < hasPicked.Count && hasPicked[index];
    }

    public void SetColor(int index, Color color)
    {
        if (index < 0 || index >= belts.Count) return;

        color = (Color)(Color32)color;
        color.a = 1f;

        EnsureSlots(index + 1);
        pickedColors[index] = color;
        hasPicked[index] = true;

        if (belts[index] != null) belts[index].SetBaseColor(color);

        planet.NotifyCodeChanged();
    }

    public void ClearColor(int index)
    {
        if (index < 0 || index >= belts.Count) return;

        if (index < hasPicked.Count) hasPicked[index] = false;
        if (belts[index] != null) belts[index].ResetBaseColor();

        planet.NotifyCodeChanged();
    }

    public void SetAllColors(Color color)
    {
        for (int i = 0; i < belts.Count; i++) SetColor(i, color);
    }

    public void ClearAllColors()
    {
        for (int i = 0; i < belts.Count; i++) ClearColor(i);
    }

    void EnsureSlots(int count)
    {
        while (pickedColors.Count < count)
        {
            pickedColors.Add(Color.white);
            hasPicked.Add(false);
        }
    }

    void ApplyPicked(AsteroidRing belt, int index)
    {
        if (index < hasPicked.Count && hasPicked[index])
            belt.SetBaseColor(pickedColors[index]);
    }

    string WriteColorCode()
    {
        int last = -1;
        for (int i = 0; i < belts.Count; i++)
            if (HasCustomColor(i)) last = i;

        if (last < 0) return "";

        var sb = new StringBuilder();
        for (int i = 0; i <= last; i++)
        {
            if (i > 0) sb.Append('.');
            sb.Append(HasCustomColor(i) ? ColorUtility.ToHtmlStringRGB(pickedColors[i]) : "_");
        }
        return sb.ToString();
    }

    void ReadColorCode(string extra)
    {
        pickedColors.Clear();
        hasPicked.Clear();
        skipClearOnce = true;

        if (string.IsNullOrWhiteSpace(extra)) return;

        string[] tokens = extra.Trim().Split('.');
        EnsureSlots(tokens.Length);

        for (int i = 0; i < tokens.Length; i++)
        {
            string t = tokens[i].Trim().TrimStart('#');

            if (t.Length == 6 &&
                int.TryParse(t, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int rgb))
            {
                pickedColors[i] = new Color32(
                    (byte)((rgb >> 16) & 0xFF), (byte)((rgb >> 8) & 0xFF), (byte)(rgb & 0xFF), 255);
                hasPicked[i] = true;
            }
        }
    }

    public void Respawn()
    {
        Clear();

        if (!keepColorsOnNewPlanet && !skipClearOnce)
        {
            pickedColors.Clear();
            hasPicked.Clear();
        }
        skipClearOnce = false;

        Spawn();
        RingsChanged?.Invoke();

        planet.NotifyCodeChanged();
    }

    void Spawn()
    {
        if (settings == null) return;

        var rng = new System.Random(planet.seed + seedOffset);

        if (rng.NextDouble() > settings.beltChance) return;

        int count = rng.Next(settings.count.x, settings.count.y + 1);
        if (count <= 0) return;

        float baseIncl = RandomIncl(rng);
        float baseTilt = PlanetOrbit.Range(rng, settings.tilt);
        float cursor = -1f;

        for (int i = 0; i < count; i++)
        {
            float incl, tilt, inner = -1f;

            if (settings.coplanar)
            {
                float j = settings.coplanarJitter;
                incl = baseIncl + PlanetOrbit.Range(rng, -j, j);
                tilt = baseTilt + PlanetOrbit.Range(rng, -j, j);
                if (cursor > 0f) inner = cursor + PlanetOrbit.Range(rng, settings.coplanarGap);
            }
            else
            {
                incl = RandomIncl(rng);
                tilt = PlanetOrbit.Range(rng, settings.tilt);
            }

            var go = new GameObject("Asteroid Ring " + i);
            go.transform.SetParent(transform, false);
            var belt = go.AddComponent<AsteroidRing>();
            belt.Init(planet, settings, rng, incl, tilt, inner);

            ApplyPicked(belt, belts.Count);
            belts.Add(belt);

            cursor = belt.OuterRadius;
        }

        Tick();
    }

    float RandomIncl(System.Random rng)
    {
        float incl = PlanetOrbit.Range(rng, settings.inclination);
        if (settings.allowNegativeInclination && rng.NextDouble() < 0.5) incl = -incl;
        return incl;
    }

    void Tick()
    {
        for (int i = 0; i < belts.Count; i++)
            if (belts[i] != null) belts[i].Tick();
    }

    void Clear()
    {
        foreach (var b in belts)
            if (b != null) Destroy(b.gameObject);
        belts.Clear();
    }
}