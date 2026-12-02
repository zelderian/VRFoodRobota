using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Кнопка "Звук" у головному меню: вмикає/вимикає фон кафе, радіо, кавомашину
/// і фритюрницю на кухні. Кліки кнопок і звуки страв лишаються, щоб був фідбек.
/// </summary>
public class SoundToggle : MonoBehaviour
{
    [SerializeField] AudioSource[] sources;   // фонові й точкові джерела обох приміщень
    [SerializeField] Text label;              // напис на кнопці

    bool muted;

    void Start()
    {
        UpdateLabel();
    }

    public void Toggle()
    {
        muted = !muted;
        foreach (var src in sources)
            if (src != null) src.mute = muted;
        UpdateLabel();
    }

    void UpdateLabel()
    {
        if (label != null)
            label.text = muted ? "Звук: вимк" : "Звук: увімк";
    }
}
