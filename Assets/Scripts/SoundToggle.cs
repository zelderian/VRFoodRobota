using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ЛР11: кнопка "Звук" у головному меню - вмикає/вимикає фон кафе, радіо
/// і кавомашину (об'єкт Audio). Кліки кнопок лишаються, щоб був фідбек.
/// </summary>
public class SoundToggle : MonoBehaviour
{
    public GameObject audioRoot;   // Audio: амбієнт і точкові джерела
    public Text label;             // напис на кнопці

    bool muted;

    void Start()
    {
        UpdateLabel();
    }

    public void Toggle()
    {
        muted = !muted;
        foreach (var src in audioRoot.GetComponentsInChildren<AudioSource>(true))
            src.mute = muted;
        UpdateLabel();
    }

    void UpdateLabel()
    {
        if (label != null)
            label.text = muted ? "Звук: вимк" : "Звук: увімк";
    }
}
