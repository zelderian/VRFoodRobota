using UnityEngine;

/// <summary>
/// ЛР7: об'єкт для дистанційної взаємодії променем.
/// Методи викликаються з Interactable Events компонента XR Simple Interactable:
///   Hover Entered / Hover Exited - підсвічування при наведенні променя;
///   Select Entered               - активація (перемикає світло або колір).
/// </summary>
public class RayActivatable : MonoBehaviour
{
    [Tooltip("Лампа, яку вмикаємо/вимикаємо (може бути порожнім)")]
    public Light targetLight;

    [Tooltip("ЛР10: звук кліку при активації (може бути порожнім)")]
    public AudioSource clickSound;

    public Color hoverColor = new Color(0.4f, 0.8f, 1f);
    public Color onColor = new Color(1f, 0.9f, 0.5f);
    public Color offColor = new Color(0.25f, 0.25f, 0.25f);

    Renderer rend;
    bool isOn = true;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        if (targetLight != null) isOn = targetLight.enabled;
        rend.material.color = isOn ? onColor : offColor;
    }

    // Hover Entered: промінь навели на об'єкт
    public void OnHoverEnter()
    {
        rend.material.color = hoverColor;
    }

    // Hover Exited: промінь прибрали
    public void OnHoverExit()
    {
        rend.material.color = isOn ? onColor : offColor;
    }

    // Select Entered: натиснули кнопку, поки промінь на об'єкті
    public void Toggle()
    {
        isOn = !isOn;
        if (targetLight != null) targetLight.enabled = isOn;
        if (clickSound != null) clickSound.Play();
        rend.material.color = isOn ? onColor : offColor;
    }
}
