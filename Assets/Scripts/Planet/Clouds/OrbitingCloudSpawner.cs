using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PixelPlanet))]
public class OrbitingCloudSpawner : MonoBehaviour
{
    public OrbitingCloudSettings settings;
    public int seedOffset = 4242;

    PixelPlanet planet;
    readonly List<OrbitingCloud> clouds = new List<OrbitingCloud>();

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
        if (clouds.Count == 0 && planet.IsGenerated) Respawn();
    }

    public void Respawn()
    {
        Clear();

        if (settings == null)
        {
            return;
        }

        var rng = new System.Random(planet.CloudSeed + seedOffset);
        int count = rng.Next(settings.count.x, settings.count.y + 1);

        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("Orbiting Cloud " + i);
            go.transform.SetParent(transform, false);
            var cloud = go.AddComponent<OrbitingCloud>();
            cloud.Init(planet, settings, rng);
            clouds.Add(cloud);
        }

        Tick();
    }

    void Tick()
    {
        for (int i = 0; i < clouds.Count; i++)
            if (clouds[i] != null) clouds[i].Tick();
    }

    void Clear()
    {
        foreach (var c in clouds)
            if (c != null) Destroy(c.gameObject);
        clouds.Clear();
    }
}