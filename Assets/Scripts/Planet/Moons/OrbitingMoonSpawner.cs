using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PixelPlanet))]
public class OrbitingMoonSpawner : MonoBehaviour
{
    public OrbitingMoonSettings settings;
    public int seedOffset = 9191;

    public event Action Respawned;

    public int Count => moons.Count;
    public IReadOnlyList<OrbitingMoon> Moons => moons;

    PixelPlanet planet;
    readonly List<OrbitingMoon> moons = new List<OrbitingMoon>();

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
        if (moons.Count == 0 && planet.IsGenerated) Respawn();
    }

    public void Respawn()
    {
        Clear();

        if (settings != null)
        {
            var rng = new System.Random(planet.MoonSeed + seedOffset);
            int count = rng.Next(settings.count.x, settings.count.y + 1);

            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Orbiting Moon " + i);
                go.transform.SetParent(transform, false);
                go.tag = "Selectable";
                var moon = go.AddComponent<OrbitingMoon>();
                moon.Init(planet, settings, rng);
                moons.Add(moon);
            }

            Tick();
        }

        Respawned?.Invoke();
    }

    void Tick()
    {
        for (int i = 0; i < moons.Count; i++)
            if (moons[i] != null) moons[i].Tick();
    }

    void Clear()
    {
        foreach (var m in moons)
            if (m != null) Destroy(m.gameObject);
        moons.Clear();
    }
}