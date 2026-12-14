using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [TextArea(1, 3)] public string text;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (TooltipView.Instance != null && !string.IsNullOrEmpty(text))
            TooltipView.Instance.Request(this, text);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TooltipView.Instance != null)
            TooltipView.Instance.Cancel(this);
    }

    void OnDisable()
    {
        if (TooltipView.Instance != null)
            TooltipView.Instance.Cancel(this);
    }

    public static TooltipTrigger Attach(GameObject target, string message)
    {
        var trigger = target.GetComponent<TooltipTrigger>();
        if (trigger == null) trigger = target.AddComponent<TooltipTrigger>();

        trigger.text = message;
        return trigger;
    }
}