using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

/// <summary>
/// ЛР8: переміщення в кафе.
///  - 5 зон Teleport Area + 1 Teleport Anchor біля столу;
///  - Continuous Move: швидкість 1.5 м/с, рух за напрямком голови;
///  - Snap Turn: 45°, розворот на 180°;
///  - Tunneling Vignette на камері, прив'язана до плавного руху і телепортації.
/// </summary>
public static class Lab8Setup
{
    const string ScenePath = "Assets/Scenes/VRCafe.unity";
    const string Starter = "Assets/Samples/XR Interaction Toolkit/3.6.0/Starter Assets/";
    const int TeleportLayer = 1 << 31;   // Interaction Layer "Teleport"

    [MenuItem("Lab 8/Додати переміщення")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        Material zoneMat = ZoneMaterial();

        // ---- зони телепортації
        var old = GameObject.Find("Teleport Zones");
        if (old != null) Object.DestroyImmediate(old);
        Transform zones = new GameObject("Teleport Zones").transform;

        Area("Zone_Entrance", zones, new Vector3(0f, 0, -2.6f), new Vector2(2.4f, 1.6f), zoneMat);
        Area("Zone_Center",   zones, new Vector3(0f, 0, 1.0f),  new Vector2(1.6f, 2.6f), zoneMat);
        Area("Zone_Counter",  zones, new Vector3(-2.3f, 0, -1f), new Vector2(1.4f, 2.2f), zoneMat);
        Area("Zone_Window",   zones, new Vector3(0f, 0, 2.8f),  new Vector2(2.4f, 1.2f), zoneMat);
        Area("Zone_Right",    zones, new Vector3(3f, 0, -1.5f), new Vector2(1.6f, 2.4f), zoneMat);
        Anchor("Anchor_Table", zones, new Vector3(2.7f, 0, 1f), -90f, zoneMat);

        // ---- провайдери руху на XR Origin
        var move = Object.FindAnyObjectByType<ContinuousMoveProvider>();
        move.moveSpeed = 1.5f;          // повільніше за ходьбу - комфортно
        move.enableStrafe = true;
        move.forwardSource = Camera.main.transform;

        var snap = Object.FindAnyObjectByType<SnapTurnProvider>();
        snap.turnAmount = 45f;
        snap.debounceTime = 0.5f;
        snap.enableTurnAround = true;

        var teleport = Object.FindAnyObjectByType<TeleportationProvider>();

        // ---- віньєтка на камері
        var cam = Camera.main.transform;
        var oldV = cam.Find("TunnelingVignette");
        if (oldV != null) Object.DestroyImmediate(oldV.gameObject);
        var vigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Starter + "TunnelingVignette/TunnelingVignette.prefab");
        var vig = (GameObject)PrefabUtility.InstantiatePrefab(vigPrefab, cam);
        var ctrl = vig.GetComponent<TunnelingVignetteController>();
        ctrl.defaultParameters.apertureSize = 0.7f;
        ctrl.defaultParameters.featheringEffect = 0.2f;
        ctrl.defaultParameters.easeInTime = 0.3f;
        ctrl.defaultParameters.easeOutTime = 0.3f;
        ctrl.locomotionVignetteProviders.Clear();
        ctrl.locomotionVignetteProviders.Add(new LocomotionVignetteProvider { locomotionProvider = move, enabled = true });
        ctrl.locomotionVignetteProviders.Add(new LocomotionVignetteProvider { locomotionProvider = teleport, enabled = true });

        EditorUtility.SetDirty(move);
        EditorUtility.SetDirty(snap);
        EditorUtility.SetDirty(ctrl);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Lab 8: переміщення додано");
    }

    static GameObject Zone(string name, Transform parent, Vector3 pos, Vector3 size, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = pos + Vector3.up * 0.01f;   // трохи над підлогою
        go.transform.localScale = size;
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }

    static void Area(string name, Transform parent, Vector3 pos, Vector2 size, Material mat)
    {
        var go = Zone(name, parent, pos, new Vector3(size.x, 0.02f, size.y), mat);
        var area = go.AddComponent<TeleportationArea>();
        area.interactionLayers = TeleportLayer;
    }

    static void Anchor(string name, Transform parent, Vector3 pos, float yaw, Material mat)
    {
        var go = Zone(name, parent, pos, new Vector3(1.0f, 0.02f, 1.0f), mat);
        go.transform.rotation = Quaternion.Euler(0, yaw, 0);   // гравець стане обличчям до столу
        var anchor = go.AddComponent<TeleportationAnchor>();
        anchor.interactionLayers = TeleportLayer;
        anchor.teleportAnchorTransform = go.transform;
    }

    static Material ZoneMaterial()
    {
        const string path = "Assets/Materials/M_TeleportZone.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Glass.mat"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", new Color(0.2f, 0.9f, 0.4f, 0.35f));  // напівпрозорий зелений
        EditorUtility.SetDirty(mat);
        return mat;
    }
}
