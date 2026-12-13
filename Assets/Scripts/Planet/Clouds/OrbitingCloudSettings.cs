using UnityEngine;

[CreateAssetMenu(menuName = "Pixel Planet/Orbiting Cloud Settings", fileName = "OrbitingCloudSettings")]
public class OrbitingCloudSettings : ScriptableObject
{
    [Header("Quantidade")]
    public Vector2Int count = new Vector2Int(5, 9);

    [Header("Orbit")]
    public Vector2 orbitRadius = new Vector2(1.02f, 1.12f);
    public Vector2 latitude = new Vector2(-55f, 55f);
    public Vector2 speedFactor = new Vector2(1.2f, 2.5f);

    [Header("Format")]
    public Vector2 radiusPixels = new Vector2(2.5f, 5f);

    [Header("Groups")]
    [Range(0f, 1f)] public float groupChance = 0.4f;
    public Vector2Int groupSize = new Vector2Int(2, 4);
    public Vector2 groupSpread = new Vector2(0.6f, 1.1f);
    public Vector2 groupRadiusScale = new Vector2(0.5f, 0.85f);
    [Range(0f, 1f)] public float groupVerticalSpread = 0.5f;

    [Header("Sorting")]
    public int frontSortingOffset = 2;
    public int backSortingOffset = -1;
}