using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Тільки для перевірки в редакторі (Meta XR Simulator): контролери в симуляторі
/// "приклеєні" до голови і дивляться вгору, тому дуга телепорту летить у стелю.
/// У Play Mode промінь телепорту виходить з-під камери під кутом вниз - цілимось головою.
/// На Quest цей код не виконується, там дуга йде від правого контролера.
/// </summary>
public class EditorTeleportAim : MonoBehaviour
{
#if UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        var go = new GameObject("EditorTeleportAim");
        go.hideFlags = HideFlags.HideInHierarchy;
        go.AddComponent<EditorTeleportAim>();
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.5f);
        Camera cam = Camera.main;
        if (cam == null) yield break;

        var aim = new GameObject("Teleport Aim (Editor)").transform;
        aim.SetParent(cam.transform, false);
        aim.localPosition = new Vector3(0.15f, -0.3f, 0.1f);
        // Дуга трохи вгору від погляду: голова рівно - ~4 м, нахил вниз - ближче (~2 м)
        aim.localRotation = Quaternion.Euler(-15f, 0f, 0f);

        foreach (var ray in FindObjectsByType<XRRayInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (ray.name.Contains("Teleport"))
            {
                ray.rayOriginTransform = aim;
                ray.velocity = 6f;   // коротша дуга - під розмір кімнати
            }
    }
#endif
}
