using UnityEngine;

/// <summary>
/// ЛР11: головне меню кафе. Висить на Canvas головного меню.
/// Методи призначені в On Click() кнопок "Почати", "Інфо", "Вихід".
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Tooltip("Панель з кнопками меню")]
    public GameObject menuPanel;

    [Tooltip("Панель з інформацією про проєкт (кнопка 'Інфо')")]
    public GameObject projectInfoPanel;

    [Tooltip("Переміщення гравця (Locomotion) - вимкнене, поки відкрите меню")]
    public GameObject locomotion;

    void Start()
    {
        // Одразу після запуску: меню перед гравцем, ходити ще не можна
        gameObject.SetActive(true);
        menuPanel.SetActive(true);
        projectInfoPanel.SetActive(false);
        if (locomotion != null) locomotion.SetActive(false);
    }

    // "Почати": ховаємо меню і даємо рухатись та взаємодіяти зі сценою
    public void StartTour()
    {
        gameObject.SetActive(false);
        if (locomotion != null) locomotion.SetActive(true);
    }

    // "Інфо": замість кнопок показуємо інформацію про проєкт
    public void ShowInfo()
    {
        menuPanel.SetActive(false);
        projectInfoPanel.SetActive(true);
    }

    // "Назад" на панелі інформації
    public void HideInfo()
    {
        projectInfoPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    // "Вихід": закриває застосунок. Працює лише в білді на Quest -
    // у редакторі застосунок - це сам Unity, тому Application.Quit() ігнорується,
    // і для перевірки просто зупиняємо Play Mode.
    public void Quit()
    {
        Debug.Log("Вихід із застосунку");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
