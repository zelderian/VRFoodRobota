using System.Collections;
using UnityEngine;

/// <summary>
/// Перевірка в редакторі через Meta XR Simulator.
/// Симулятор стартує з шоломом на рівні підлоги (y = 0), тому в Play Mode
/// піднімаю VR-риг на зріст людини. У зібраній програмі на Quest
/// цей код не виконується - там висоту дає справжній трекінг.
/// </summary>
public class SimulatorHeadHeight : MonoBehaviour
{
    const float EyeHeight = 1.6f;

#if UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        var go = new GameObject("SimulatorHeadHeight");
        go.hideFlags = HideFlags.HideInHierarchy;
        go.AddComponent<SimulatorHeadHeight>();
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.5f);   // чекаємо перші дані трекінгу
        Camera cam = Camera.main;
        if (cam == null || cam.transform.position.y > 0.5f) yield break;

        foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            string n = mb.GetType().Name;
            if (n == "OVRCameraRig")
            {
                mb.transform.position += Vector3.up * EyeHeight;
                break;
            }
            if (n == "XROrigin")
            {
                // Піднімаю лише Camera Offset: сам XR Origin лишається на підлозі,
                // тому Character Controller має правильний зріст і стикається зі стінами
                Transform offset = mb.transform.Find("Camera Offset");
                if (offset != null) offset.localPosition += Vector3.up * EyeHeight;
                break;
            }
        }
    }
#endif
}
