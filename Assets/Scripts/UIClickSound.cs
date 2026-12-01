using UnityEngine;

/// <summary>
/// ЛР11: звук натискання кнопок. Висить на Canvas разом з AudioSource,
/// PlayClick() додано в On Click() кожної кнопки.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class UIClickSound : MonoBehaviour
{
    public AudioClip clickClip;
    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    public void PlayClick()
    {
        // PlayOneShot не перериває попередній звук - можна швидко клацати кілька разів
        source.PlayOneShot(clickClip);
    }
}
