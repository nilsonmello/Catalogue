using UnityEngine;

public class CelestialInfo : MonoBehaviour
{
    [SerializeField] private int nameSize = 5;
    [SerializeField] private string[] descriptions;

    public string DisplayName { get; private set; }
    public string Description { get; private set; }

    PixelPlanet planet;

    void Awake()
    {
        planet = GetComponent<PixelPlanet>();
    }

    void OnEnable()
    {
        if (planet != null) planet.Generated += RollFromPlanet;
    }

    void OnDisable()
    {
        if (planet != null) planet.Generated -= RollFromPlanet;
    }

    void Start()
    {
        if (planet != null && planet.IsGenerated && DisplayName == null)
            RollFromPlanet();
    }

    void RollFromPlanet()
    {
        Roll(new System.Random(planet.IdentitySeed + 4242));
    }

    public void Roll(System.Random rng, string[] pool = null)
    {
        var list = (pool != null && pool.Length > 0) ? pool : descriptions;

        DisplayName = NameGenerator.Generate(rng, nameSize);
        Description = (list != null && list.Length > 0) ? list[rng.Next(list.Length)] : "";
    }
}