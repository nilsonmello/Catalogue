using UnityEngine;

public class TooltipRegistry : MonoBehaviour
{
    [System.Serializable]
    public class Entry
    {
        public GameObject target;
        [TextArea(1, 3)] public string text;
    }

    [SerializeField] private Entry[] entries;

    void Awake()
    {
        if (entries == null) return;

        foreach (var e in entries)
            if (e.target != null) TooltipTrigger.Attach(e.target, e.text);
    }
}