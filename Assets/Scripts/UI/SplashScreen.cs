using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashScreen : MonoBehaviour
{
    [SerializeField] private Image firstImage;   
    [SerializeField] private Image secondImage;  

    [SerializeField] private float firstStartDelay = 1f;
    [SerializeField] private float firstFadeIn = 1f;
    [SerializeField] private float firstHold = 1.5f;
    [SerializeField] private float firstFadeOut = 1f;

    [SerializeField] private float delayAfterFirst = 1f;
    [SerializeField] private float secondFadeOut = 1f;

    void Start()
    {
        SetAlpha(firstImage, 0f);
        SetAlpha(secondImage, 1f);

        StartCoroutine(PlaySplash());
    }

    IEnumerator PlaySplash()
    {
        yield return new WaitForSecondsRealtime(firstStartDelay);

        yield return Fade(firstImage, 0f, 1f, firstFadeIn);
        yield return new WaitForSecondsRealtime(firstHold);
        yield return Fade(firstImage, 1f, 0f, firstFadeOut);

        yield return new WaitForSecondsRealtime(delayAfterFirst);

        yield return Fade(secondImage, 1f, 0f, secondFadeOut);
    }

    IEnumerator Fade(Image img, float from, float to, float duration)
    {
        if (duration <= 0f)
        {
            SetAlpha(img, to);
            yield break;
        }

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            SetAlpha(img, Mathf.Lerp(from, to, t / duration));
            yield return null;
        }

        SetAlpha(img, to);
    }

    void SetAlpha(Image img, float a)
    {
        if (img == null) return;
        Color c = img.color;
        c.a = a;
        img.color = c;
    }
}