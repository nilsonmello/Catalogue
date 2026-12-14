using UnityEngine;
using UnityEngine.EventSystems;

public class CatalogueAudio : MonoBehaviour
{
    const string KeyMaster = "audio_master";
    const string KeyMusic = "audio_music";
    const string KeySfx = "audio_sfx";
    const string KeyMuted = "audio_muted";

    [SerializeField] private PixelPlanet planet;
    [SerializeField] private ColliderCheck selector;

    [SerializeField] private AudioClip generateClip;
    [SerializeField] private AudioClip selectPlanetClip;
    [SerializeField] private AudioClip selectMoonClip;
    [SerializeField] private AudioClip deselectClip;
    [SerializeField] private AudioClip uiClickClip;
    [SerializeField, Range(0f, 0.3f)] private float pitchJitter = 0.05f;
    [SerializeField, Min(1)] private int sfxVoices = 4;

    [SerializeField] private AudioClip ambientClip;
    [SerializeField] private float ambientFadeIn = 4f;
    [SerializeField] private bool startOnFirstInput = true;

    [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.7f;
    [SerializeField] private bool rememberSettings = true;

    public float MasterVolume => masterVolume;
    public float MusicVolume => musicVolume;
    public float SfxVolume => sfxVolume;
    public bool Muted { get; private set; }

    AudioSource music;
    AudioSource[] voices;
    int nextVoice;
    float ambientFade;
    bool ambientStarted;
    string lastCode;

    void Awake()
    {
        if (rememberSettings)
        {
            masterVolume = PlayerPrefs.GetFloat(KeyMaster, masterVolume);
            musicVolume = PlayerPrefs.GetFloat(KeyMusic, musicVolume);
            sfxVolume = PlayerPrefs.GetFloat(KeySfx, sfxVolume);
            Muted = PlayerPrefs.GetInt(KeyMuted, 0) == 1;
        }

        music = gameObject.AddComponent<AudioSource>();
        music.clip = ambientClip;
        music.loop = true;
        music.playOnAwake = false;
        music.spatialBlend = 0f;
        music.volume = 0f;

        voices = new AudioSource[sfxVoices];
        for (int i = 0; i < voices.Length; i++)
        {
            voices[i] = gameObject.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
            voices[i].spatialBlend = 0f;
        }
    }

    void OnEnable()
    {
        if (planet != null)
        {
            if (planet.IsGenerated) lastCode = planet.WorldCode;
            planet.Generated += OnGenerated;
        }

        if (selector != null) selector.SelectionChanged += OnSelection;
    }

    void OnDisable()
    {
        if (planet != null) planet.Generated -= OnGenerated;
        if (selector != null) selector.SelectionChanged -= OnSelection;
    }

    void Start()
    {
        if (!startOnFirstInput) StartAmbient();
    }

    void Update()
    {
        if (!ambientStarted && startOnFirstInput && Input.anyKeyDown) StartAmbient();

        if (ambientStarted)
        {
            ambientFade = ambientFadeIn > 0f
                ? Mathf.MoveTowards(ambientFade, 1f, Time.unscaledDeltaTime / ambientFadeIn)
                : 1f;
        }

        music.volume = Muted ? 0f : ambientFade * musicVolume * masterVolume;

        if (uiClickClip != null && Input.GetMouseButtonDown(0) &&
            EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            PlaySfx(uiClickClip, 0.6f);
        }
    }

    void StartAmbient()
    {
        if (ambientStarted || ambientClip == null) return;

        ambientStarted = true;
        music.Play();
    }

    void OnGenerated()
    {
        string code = planet.WorldCode;
        bool first = lastCode == null;
        bool changed = code != lastCode;
        lastCode = code;

        if (!first && changed) PlaySfx(generateClip);
    }

    void OnSelection(Collider2D target)
    {
        if (target == null)
        {
            PlaySfx(deselectClip, 0.8f);
            return;
        }

        bool isPlanet = target.GetComponent<PixelPlanet>() != null;

        AudioClip clip = isPlanet ? selectPlanetClip : selectMoonClip;
        if (clip == null) clip = isPlanet ? selectMoonClip : selectPlanetClip;

        PlaySfx(clip);
    }

    public void PlaySfx(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null || Muted) return;

        var src = voices[nextVoice];
        nextVoice = (nextVoice + 1) % voices.Length;

        src.pitch = pitch * (1f + Random.Range(-pitchJitter, pitchJitter));
        src.PlayOneShot(clip, volume * sfxVolume * masterVolume);
    }

    public void SetMasterVolume(float v) { masterVolume = Mathf.Clamp01(v); Save(); }
    public void SetMusicVolume(float v)  { musicVolume = Mathf.Clamp01(v);  Save(); }
    public void SetSfxVolume(float v)    { sfxVolume = Mathf.Clamp01(v);    Save(); }
    public void SetMuted(bool value)     { Muted = value; Save(); }
    public void ToggleMute()             => SetMuted(!Muted);

    void Save()
    {
        if (!rememberSettings) return;

        PlayerPrefs.SetFloat(KeyMaster, masterVolume);
        PlayerPrefs.SetFloat(KeyMusic, musicVolume);
        PlayerPrefs.SetFloat(KeySfx, sfxVolume);
        PlayerPrefs.SetInt(KeyMuted, Muted ? 1 : 0);
    }
}