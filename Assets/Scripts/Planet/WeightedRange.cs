using System;
using UnityEngine;

[Serializable]
public struct WeightedRange
{
    public string label;
    public Vector2 range;
    [Min(0f)] public float weight;

    public WeightedRange(string label, float min, float max, float weight)
    {
        this.label = label;
        range = new Vector2(min, max);
        this.weight = weight;
    }

    public static float Pick(WeightedRange[] options, System.Random rng, Vector2 fallback)
    {
        if (options == null || options.Length == 0)
            return PlanetOrbit.Range(rng, fallback);

        float total = 0f;
        foreach (var o in options) total += Mathf.Max(0f, o.weight);

        if (total <= 0f)
            return PlanetOrbit.Range(rng, options[rng.Next(options.Length)].range);

        float roll = (float)rng.NextDouble() * total;
        foreach (var o in options)
        {
            roll -= Mathf.Max(0f, o.weight);
            if (roll <= 0f) return PlanetOrbit.Range(rng, o.range);
        }

        return PlanetOrbit.Range(rng, options[options.Length - 1].range);
    }
}
