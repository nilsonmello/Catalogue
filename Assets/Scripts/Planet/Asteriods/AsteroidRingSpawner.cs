using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PixelPlanet))]
public class AsteroidRingSpawner : MonoBehaviour
{
    public AsteroidRingSettings settings;
    public int seedOffset = 5151;

    PixelPlanet planet;
    readonly List<AsteroidRing> belts = new List<AsteroidRing>();

    void Awake()
    {
        planet = GetComponent<PixelPlanet>();
    }

    void OnEnable()
    {
        planet.Generated += Respawn;
        planet.Rendered += Tick;
    }

    void OnDisable()
    {
        planet.Generated -= Respawn;
        planet.Rendered -= Tick;
    }

    void Start()
    {
        if (belts.Count == 0 && planet.IsGenerated) Respawn();
    }

    public void Respawn()
    {
        Clear();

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
