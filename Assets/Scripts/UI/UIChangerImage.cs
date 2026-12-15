using UnityEngine;
using UnityEngine.UI;

public class UIChancerImage : MonoBehaviour
{
    private bool showImage;
    
    [SerializeField] private ScreenshotButton screenshot;
    private Image image;

    [SerializeField] private Sprite showUIImage;
    [SerializeField] private Sprite hideUIImage;
    void Awake()
    {
        image = GetComponent<Image>();
    }

    void Update()
    {
        ChangeBool(screenshot.hideUI);
        ChangeImage(showImage);
    }

    void ChangeBool(bool show)
    {
        showImage = show;
    }

    void ChangeImage(bool ui)
    {
        if (ui)
        {
            image.sprite = showUIImage;
        }
        else
        {
            image.sprite = hideUIImage;
        }
    }

}