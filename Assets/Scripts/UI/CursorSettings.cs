using UnityEngine;
using UnityEngine.UI;

public class CursorSettings : MonoBehaviour
{
    const string KeySensitivity = "cursor_sensitivity";
    const string KeyFollowSpeed = "cursor_follow_speed";

    [SerializeField] private MouseFollow mouseFollow;
    [SerializeField] private SmoothFollow smoothFollow;

    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider followSpeedSlider;

    [SerializeField] private Vector2 sensitivityRange = new Vector2(0.02f, 1f);
    [SerializeField] private Vector2 followSpeedRange = new Vector2(0.002f, 0.1f);

    [SerializeField] private bool rememberSettings = true;

    float defaultSensitivity;
    float defaultFollowSpeed;

    public float Sensitivity => mouseFollow != null ? mouseFollow.moveSpeed : 0f;
    public float FollowSpeed => smoothFollow != null ? smoothFollow.followSpeed : 0f;

    void Awake()
    {
        if (mouseFollow != null) defaultSensitivity = mouseFollow.moveSpeed;
        if (smoothFollow != null) defaultFollowSpeed = smoothFollow.followSpeed;

        if (!rememberSettings) return;

        if (PlayerPrefs.HasKey(KeySensitivity))
            ApplySensitivity(PlayerPrefs.GetFloat(KeySensitivity));

        if (PlayerPrefs.HasKey(KeyFollowSpeed))
            ApplyFollowSpeed(PlayerPrefs.GetFloat(KeyFollowSpeed));
    }

    void OnEnable()
    {
        Bind(sensitivitySlider, Sensitivity, sensitivityRange, OnSensitivitySlider);
        Bind(followSpeedSlider, FollowSpeed, followSpeedRange, OnFollowSpeedSlider);
    }

    void OnDisable()
    {
        if (sensitivitySlider != null) sensitivitySlider.onValueChanged.RemoveListener(OnSensitivitySlider);
        if (followSpeedSlider != null) followSpeedSlider.onValueChanged.RemoveListener(OnFollowSpeedSlider);
    }

    static void Bind(Slider slider, float currentValue, Vector2 range,
                     UnityEngine.Events.UnityAction<float> callback)
    {
        if (slider == null) return;

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.SetValueWithoutNotify(ValueToSlider(currentValue, range));
        slider.onValueChanged.AddListener(callback);
    }

    void OnSensitivitySlider(float t)
    {
        SetSensitivity(SliderToValue(t, sensitivityRange));
    }

    void OnFollowSpeedSlider(float t)
    {
        SetFollowSpeed(SliderToValue(t, followSpeedRange));
    }

    static float SliderToValue(float t, Vector2 range)
    {
        float min = Mathf.Max(0.0001f, range.x);
        float max = Mathf.Max(min, range.y);
        return Mathf.Exp(Mathf.Lerp(Mathf.Log(min), Mathf.Log(max), Mathf.Clamp01(t)));
    }

    static float ValueToSlider(float value, Vector2 range)
    {
        float min = Mathf.Max(0.0001f, range.x);
        float max = Mathf.Max(min, range.y);
        value = Mathf.Clamp(value, min, max);
        return Mathf.InverseLerp(Mathf.Log(min), Mathf.Log(max), Mathf.Log(value));
    }

    void RefreshUI()
    {
        if (sensitivitySlider != null)
            sensitivitySlider.SetValueWithoutNotify(ValueToSlider(Sensitivity, sensitivityRange));

        if (followSpeedSlider != null)
            followSpeedSlider.SetValueWithoutNotify(ValueToSlider(FollowSpeed, followSpeedRange));
    }

    void ApplySensitivity(float value)
    {
        if (mouseFollow != null) mouseFollow.moveSpeed = value;
    }

    void ApplyFollowSpeed(float value)
    {
        if (smoothFollow != null) smoothFollow.followSpeed = value;
    }

    public void SetSensitivity(float value)
    {
        ApplySensitivity(value);
        if (rememberSettings) PlayerPrefs.SetFloat(KeySensitivity, value);
    }

    public void SetFollowSpeed(float value)
    {
        ApplyFollowSpeed(value);
        if (rememberSettings) PlayerPrefs.SetFloat(KeyFollowSpeed, value);
    }

    public void ResetToDefaults()
    {
        SetSensitivity(defaultSensitivity);
        SetFollowSpeed(defaultFollowSpeed);
        RefreshUI();
    }
}