using UnityEngine;

public static class PixelNoise
{
    static readonly int[] bayer4 = {
         0,  8,  2, 10,
        12,  4, 14,  6,
         3, 11,  1,  9,
        15,  7, 13,  5
    };

    public static float Bayer(int x, int y)
    {
        return (bayer4[(y & 3) * 4 + (x & 3)] + 0.5f) / 16f;
    }

    public static float FBM(Vector3 p, int octaves = 3)
    {
        float sum = 0, amp = 0.5f, norm = 0;
        for (int o = 0; o < octaves; o++) { sum += Noise(p) * amp; norm += amp; p *= 2f; amp *= 0.5f; }
        return sum / norm;
    }

    static float Hash(int x, int y, int z)
    {
        int n = x * 374761393 + y * 668265263 + z * 1274126177;
        n = (n ^ (n >> 13)) * 1274126177;
        return ((n ^ (n >> 16)) & 0x7fffffff) / (float)0x7fffffff;
    }

    public static float Noise(Vector3 p)
    {
        int xi = Mathf.FloorToInt(p.x), yi = Mathf.FloorToInt(p.y), zi = Mathf.FloorToInt(p.z);
        float fx = p.x - xi, fy = p.y - yi, fz = p.z - zi;
        fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy); fz = fz * fz * (3 - 2 * fz);

        float x00 = Mathf.Lerp(Hash(xi, yi, zi),         Hash(xi + 1, yi, zi),         fx);
        float x10 = Mathf.Lerp(Hash(xi, yi + 1, zi),     Hash(xi + 1, yi + 1, zi),     fx);
        float x01 = Mathf.Lerp(Hash(xi, yi, zi + 1),     Hash(xi + 1, yi, zi + 1),     fx);
        float x11 = Mathf.Lerp(Hash(xi, yi + 1, zi + 1), Hash(xi + 1, yi + 1, zi + 1), fx);
        return Mathf.Lerp(Mathf.Lerp(x00, x10, fy), Mathf.Lerp(x01, x11, fy), fz);
    }
}