using UnityEngine;

/// <summary>
/// ЛР11: інформаційна панель на стіні (меню страв кафе).
/// Open() - з кнопки на стіні, Close() - з кнопки "X" на панелі.
/// </summary>
public class InfoPanel : MonoBehaviour
{
    public GameObject panel;

    void Start()
    {
        panel.SetActive(false);   // на старті панель схована
    }

    public void Open()
    {
        panel.SetActive(true);
    }

    public void Close()
    {
        panel.SetActive(false);
    }

    // Кнопка на стіні працює як перемикач: відкрити / закрити
    public void Toggle()
    {
        panel.SetActive(!panel.activeSelf);
    }
}
