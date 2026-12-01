using UnityEngine;

/// <summary>
/// Перевірка в редакторі через Meta XR Simulator.
/// Симулятор стартує з шоломом на рівні підлоги (y = 0), тому в Play Mode
/// піднімаю OVRCameraRig на зріст людини. У зібраній програмі на Quest
/// цей код не виконується - там висоту дає справжній трекінг (Floor Level).
/// </summary>
public static class SimulatorHeadHeight
{
    const float EyeHeight = 1.6f;

#if UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Apply()
    {
        var rig = Object.FindAnyObjectByType<OVRCameraRig>();
        if (rig != null)
            rig.transform.position += Vector3.up * EyeHeight;
    }
#endif
}
