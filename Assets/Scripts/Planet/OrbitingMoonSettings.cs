using UnityEngine;

[CreateAssetMenu(menuName = "Pixel Planet/Orbiting Moon Settings", fileName = "OrbitingMoonSettings")]
public class OrbitingMoonSettings : ScriptableObject
{
    [Header("Quantity")]
    public Vector2Int count = new Vector2Int(1, 3);

    [Header("Orbit")]
    public WeightedRange[] orbitRadiusTiers =
    {
        new WeightedRange("near",  1.4f, 1.7f, 40f),
        new WeightedRange("Mid",    1.8f, 2.3f, 40f),
        new WeightedRange("Distant", 2.5f, 3.2f, 20f),
    };
    public Vector2 inclination = new Vector2(8f, 25f);
    public Vector2 orbitTilt = new Vector2(-15f, 15f);
    public Vector2 speed = new Vector2(10f, 35f);
    public bool allowRetrograde = true;

    [Header("Apperance")]
    public WeightedRange[] radiusPixelsTiers =
    {
        new WeightedRange("tiny", 1.5f, 2.5f, 50f),
        new WeightedRange("medium",   3f,   4f,   35f),
        new WeightedRange("large",  4.5f, 6f,   15f),
    };
    public Color[] colors;
    public bool shaded = true;

    [Header("Info")]
    public string[] descriptions;

    [Header("Trail")]
    public Color pathColor = new Color(1f, 1f, 1f, 0.5f);
    public float pathDotSpacing = 4f;
    [Min(1)] public int pathDotSize = 1;

    [Header("Sorting")]
    public int frontSortingOffset = 3;
    public int backSortingOffset = -2;
}