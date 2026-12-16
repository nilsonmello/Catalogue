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

    public Color[] colors = DefaultColors();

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

    public static Color[] DefaultColors() => new Color[]
    {
        new Color32(0x5e, 0x5a, 0x66, 255),
        new Color32(0xa8, 0xa2, 0xad, 255),
        new Color32(0xc2, 0xa2, 0x7a, 255),
        new Color32(0xa8, 0x66, 0x4a, 255),
        new Color32(0x2f, 0x2b, 0x3a, 255),
        new Color32(0xd6, 0xd0, 0xc4, 255),

        new Color32(0xe4, 0xee, 0xf5, 255),
        new Color32(0xa9, 0xd0, 0xe6, 255),
        new Color32(0x4f, 0x7f, 0xa8, 255),
        new Color32(0x7f, 0xd1, 0xc7, 255),
        new Color32(0xb9, 0xa9, 0xd9, 255),
        new Color32(0x2b, 0x3f, 0x66, 255),

        new Color32(0x8e, 0x5f, 0xc4, 255),
        new Color32(0xc4, 0x57, 0x7f, 255),
        new Color32(0xd1, 0xa6, 0x40, 255),
        new Color32(0x4f, 0xa5, 0x8c, 255),
        new Color32(0xd9, 0x70, 0x3a, 255),
        new Color32(0xa6, 0xc9, 0x3f, 255),

        new Color32(0x6f, 0x7a, 0x85, 255),
        new Color32(0xb4, 0xbe, 0xc7, 255),
        new Color32(0x9c, 0x6b, 0x3c, 255),
        new Color32(0xb8, 0x64, 0x3f, 255),
        new Color32(0xd4, 0xb0, 0x4a, 255),
        new Color32(0x7c, 0x8f, 0xa8, 255),
    };

    [ContextMenu("Fill Default Colors")]
    void FillDefaultColors()
    {
        colors = DefaultColors();
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}