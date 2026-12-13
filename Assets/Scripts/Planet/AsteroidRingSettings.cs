using UnityEngine;

[CreateAssetMenu(menuName = "Pixel Planet/Asteroid Ring Settings", fileName = "AsteroidRingSettings")]
public class AsteroidRingSettings : ScriptableObject
{
    [Header("Quantity")]
    [Range(0f, 1f)] public float beltChance = 1f;
    public Vector2Int count = new Vector2Int(1, 2);

    [Header("Angle")]
    public Vector2 inclination = new Vector2(10f, 40f);
    public Vector2 tilt = new Vector2(-25f, 25f);
    public bool allowNegativeInclination = true;

    [Header("Same Plane")]
    public bool coplanar = true;
    public float coplanarJitter = 1.5f;
    public Vector2 coplanarGap = new Vector2(0.1f, 0.3f);

    [Header("Size")]
    public WeightedRange[] innerRadiusTiers =
    {
        new WeightedRange("Near",  1.3f, 1.5f, 40f),
        new WeightedRange("Mid",    1.6f, 2.0f, 40f),
        new WeightedRange("Distant", 2.1f, 2.6f, 20f),
    };
    public WeightedRange[] widthTiers =
    {
        new WeightedRange("Thin",  0.15f, 0.3f,  40f),
        new WeightedRange("Mid", 0.35f, 0.6f,  40f),
        new WeightedRange("Thick", 0.7f,  1.0f,  20f),
    };

    [Header("Asteroids")]
    public Vector2 density = new Vector2(400f, 900f);
    public int maxPerBelt = 600;
    public WeightedRange[] radiusPixelsTiers =
    {
        new WeightedRange("Dust",  0.5f, 0.9f, 65f),
        new WeightedRange("Tiny", 1f,   1.5f, 28f),
        new WeightedRange("Large",  1.8f, 2.6f, 7f),
    };
    public Vector2 thickness = new Vector2(0.01f, 0.06f);
    public Color[] colors;
    [Range(0f, 0.6f)] public float brightnessJitter = 0.25f;
    [Range(0f, 1f)] public float irregularity = 0.35f;

    [Header("Movement")]
    public Vector2 speed = new Vector2(8f, 25f);
    public bool keplerian = true;
    public bool allowRetrograde = true;

    [Header("Shadow")]
    public bool planetShadow = true;
    public float shadowSoftness = 0.12f;

    [Header("Sorting")]
    public int frontSortingOffset = 1;
    public int backSortingOffset = -3;
}
