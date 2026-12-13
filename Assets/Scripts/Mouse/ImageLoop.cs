using UnityEngine;

public class ImageLoop : MonoBehaviour
{
    private SpriteRenderer renderer;

    private int index = 0;
    private float counter = 0f;

    [SerializeField] private Sprite[] sprites;
    [SerializeField] private float interval = 0.3f;

    void Awake()
    {
        renderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        renderer.sprite = sprites[0];
        Cursor.visible = false;
    }

    void Update()
    {
        LoopImage();
    }

    private void LoopImage()
    {
        counter += Time.deltaTime;

        if (counter > interval)
        {
            counter = 0;
            index++;

            if(index >= sprites.Length)
            {
                index = 0;
            }
        }
        renderer.sprite = sprites[index];
    }
}