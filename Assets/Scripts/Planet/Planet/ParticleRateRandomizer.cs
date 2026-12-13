using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleRateRandomizer : MonoBehaviour
{
    public PixelPlanet planet;

    public Vector2 rateRange = new Vector2(5f, 30f);

    public bool useSystemSeed = true;
    public int seedOffset = 3131;

    public bool clearOnGenerate = true;

    [SerializeField] float currentRate;

    ParticleSystem ps;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        if (planet == null) planet = GetComponentInParent<PixelPlanet>();
    }

    void OnEnable()
    {
        if (planet != null) planet.Generated += Randomize;
    }

    void OnDisable()
    {
        if (planet != null) planet.Generated -= Randomize;
    }

    void Start()
    {
        if (planet == null)
        {
            return;
        }

        if (planet.IsGenerated) Randomize();
    }

    public void Randomize()
    {
        float t = useSystemSeed && planet != null
            ? (float)new System.Random(planet.seed + seedOffset).NextDouble()
            : Random.value;

        currentRate = Mathf.Lerp(rateRange.x, rateRange.y, t);

        var emission = ps.emission;
        emission.rateOverTime = currentRate;

        if (clearOnGenerate)
        {
            ps.Clear();
            ps.Play();
        }
    }
}