using UnityEngine;

public static class PlanetOrbit
{
    public static Texture2D CreateSprite(SpriteRenderer sr, PixelPlanet planet, int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        float ppu = planet.resolution / planet.diameterUnits;
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.zero, ppu);
        sr.sortingLayerID = planet.GetComponent<SpriteRenderer>().sortingLayerID;
        return tex;
    }

    public static void Place(Transform t, PixelPlanet planet, Vector3 dir, int w, int h, out int gridX, out int gridY)
    {
        float half = planet.resolution * 0.5f;
        int px = Mathf.RoundToInt(dir.x * half - w * 0.5f);
        int py = Mathf.RoundToInt(dir.y * half - h * 0.5f);
        float ppu = planet.resolution / planet.diameterUnits;
        t.localPosition = new Vector3(px / ppu, py / ppu, 0f);

        gridX = px + Mathf.RoundToInt(half);
        gridY = py + Mathf.RoundToInt(half);
    }

    public static void Sort(SpriteRenderer sr, PixelPlanet planet, Vector3 dir, int frontOffset, int backOffset)
    {
        int baseOrder = planet.GetComponent<SpriteRenderer>().sortingOrder;
        sr.sortingOrder = baseOrder + (dir.z >= 0f ? frontOffset : backOffset);
    }

    public static float WrapLight(Vector3 n, Vector3 light, float wrap)
    {
        return Mathf.Clamp01((Vector3.Dot(n, light) + wrap) / (1f + wrap));
    }

    public static float Darkness(PixelPlanet planet, float light, int gridX, int gridY)
    {
        int steps = Mathf.Max(1, planet.shadowSteps);
        float t = light * steps;
        if (planet.dither) t += (PixelNoise.Bayer(gridX, gridY) - 0.5f) * planet.ditherSpread;
        int shade = Mathf.Clamp(Mathf.RoundToInt(t), 0, steps);
        return 1f - shade / (float)steps;
    }

    public static float PlanetShadow(Vector3 dir, Vector3 light)
    {
        float along = Vector3.Dot(dir, light);
        if (along >= 0f) return 0f;

        Vector3 perp = dir - light * along;
        return perp.sqrMagnitude < 1f ? 1f : 0f;
    }

    public static float Range(System.Random rng, float a, float b) => a + (float)rng.NextDouble() * (b - a);
    public static float Range(System.Random rng, Vector2 r) => Range(rng, r.x, r.y);
}