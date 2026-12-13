using System;
using UnityEngine;

public class CelestialInfo : MonoBehaviour
{
    [SerializeField] private int nameSize = 5;
    [SerializeField] private string[] descriptions;

    public string DisplayName { get; private set; }
    public string Description { get; private set; }

    public Func<string> StatsProvider;

    PixelPlanet planet;
    OrbitingMoonSpawner moonSpawner;

    void Awake()
    {
        planet = GetComponent<PixelPlanet>();
        moonSpawner = GetComponent<OrbitingMoonSpawner>();
    }

    void OnEnable()
    {
        if (planet != null) planet.Generated += RollFromPlanet;
    }

    void OnDisable()
    {
        if (planet != null) planet.Generated -= RollFromPlanet;
    }

    void Start()
    {
        if (planet != null && planet.IsGenerated && DisplayName == null)
            RollFromPlanet();
    }

    void RollFromPlanet()
    {
        Roll(new System.Random(planet.IdentitySeed + 4242));
    }

    public void Roll(System.Random rng, string[] pool = null)
    {
        var list = (pool != null && pool.Length > 0) ? pool : descriptions;

        DisplayName = NameGenerator.Generate(rng, nameSize);
        Description = (list != null && list.Length > 0) ? list[rng.Next(list.Length)] : "";
    }

    public static int PlanetRadiusKm(PixelPlanet p)
    {
        var rng = new System.Random(p.IdentitySeed + 7777);
        return Mathf.RoundToInt(PlanetOrbit.Range(rng, 2400f, 68000f) / 10f) * 10;
    }

    public string GetStatsText()
    {
        if (StatsProvider != null) return StatsProvider();
        if (planet != null) return BuildPlanetStats();
        return "";
    }

    string BuildPlanetStats()
    {
        float rot = Mathf.Abs(planet.targetRotationSpeed);
        string day = rot < 0.5f ? "tidally locked" : InfoFormat.Num(360f / rot) + " h";
        string spin = planet.targetRotationSpeed < 0f ? "retrograde" : "prograde";
        int moons = moonSpawner != null ? moonSpawner.Count : 0;

        return string.Join("\n",
            InfoFormat.Line("radius", InfoFormat.Km(PlanetRadiusKm(planet))),
            InfoFormat.Line("day length", day),
            InfoFormat.Line("rotation", spin),
            InfoFormat.Line("axial tilt", InfoFormat.Num(Mathf.Abs(planet.axialTilt)) + "°"),
            InfoFormat.Line("moons", moons.ToString()));
    }
}