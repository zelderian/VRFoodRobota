using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// ЛР9: освітлення кафе.
///  - Directional Light (сонце крізь вікно) у режимі Mixed;
///  - Ambient: Gradient, щоб тіні не були чорними;
///  - 3 Point Lights (дві лампи над столами + лампа над прилавком) і 2 Spot Lights (акценти);
///  - Static (Contribute GI) для кімнати й меблів, Baked GI з параметрами під Quest;
///  - Light Probe Group на 30 проб для рухомих страв.
/// </summary>
public static class Lab9Setup
{
    const string ScenePath = "Assets/Scenes/VRCafe.unity";
    const string LightingPath = "Assets/Scenes/VRCafe_Lighting.lighting";

    [MenuItem("Lab 9/1. Налаштувати освітлення")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        Transform lights = GameObject.Find("Lights").transform;

        // ---- сонце: Mixed - пряме світло й тіні в реальному часі, непряме запікається
        Light sun = GameObject.Find("Directional Light").GetComponent<Light>();
        sun.lightmapBakeType = LightmapBakeType.Mixed;
        sun.intensity = 1.2f;
        sun.useColorTemperature = true;
        sun.colorTemperature = 5500f;          // тепле денне світло
        sun.color = Color.white;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.8f;

        // ---- Point Lights: дві лампи над столами (Mixed - їх вмикає промінь з ЛР7) і лампа над прилавком (Baked)
        SetupPoint(GameObject.Find("Lamp_1").GetComponent<Light>(), LightmapBakeType.Mixed, LightShadows.None, 5f, 1.5f);
        SetupPoint(GameObject.Find("Lamp_2").GetComponent<Light>(), LightmapBakeType.Mixed, LightShadows.None, 5f, 1.5f);
        Light counterLamp = GetOrCreate("Lamp_Counter", lights, new Vector3(-2.9f, 2.8f, -1f)).GetComponent<Light>();
        SetupPoint(counterLamp, LightmapBakeType.Baked, LightShadows.Soft, 4f, 1.2f);
        counterLamp.color = new Color(1f, 0.85f, 0.65f);

        // ---- Spot Lights: акцент на піцу (Mixed, бо піцу переносять) і на вітрину прилавка (Baked)
        Light spotPizza = GetOrCreate("Spot_Pizza", lights, new Vector3(-1.5f, 2.9f, 1f)).GetComponent<Light>();
        SetupSpot(spotPizza, LightmapBakeType.Mixed, 35f, 4f, 3f);
        Light spotCounter = GetOrCreate("Spot_Counter", lights, new Vector3(-2.6f, 2.9f, -1f)).GetComponent<Light>();
        SetupSpot(spotCounter, LightmapBakeType.Baked, 50f, 4f, 2.5f);
        spotCounter.transform.rotation = Quaternion.LookRotation(new Vector3(-3.4f, 1f, -1f) - spotCounter.transform.position);

        // ---- Ambient: градієнт небо/горизонт/підлога - підсвічує тіні
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.6f, 0.7f);
        RenderSettings.ambientEquatorColor = new Color(0.45f, 0.42f, 0.38f);
        RenderSettings.ambientGroundColor = new Color(0.25f, 0.22f, 0.2f);
        RenderSettings.ambientIntensity = 1f;

        // ---- Static: кімната й меблі (не рухаються), страви й інтерактивні об'єкти - ні
        MarkStatic(GameObject.Find("Room"), true);
        MarkStatic(GameObject.Find("Window"), false);           // прозоре скло не запікаємо
        MarkStatic(GameObject.Find("Furniture"), true);
        MarkStatic(GameObject.Find("Food"), false);
        MarkStatic(GameObject.Find("Interactive"), false);
        MarkStatic(GameObject.Find("Teleport Zones"), false);

        // ---- налаштування запікання під Quest
        var ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(LightingPath);
        if (ls == null)
        {
            ls = new LightingSettings { name = "VRCafe_Lighting" };
            AssetDatabase.CreateAsset(ls, LightingPath);
        }
        ls.bakedGI = true;
        ls.realtimeGI = false;                                   // realtime GI занадто дорогий для Quest
        ls.mixedBakeMode = MixedLightingMode.IndirectOnly;       // Baked Indirect
        ls.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU;
        ls.lightmapResolution = 10f;                              // 10 текселів на метр
        ls.lightmapMaxSize = 1024;
        ls.lightmapCompression = LightmapCompression.NormalQuality;
        ls.directionalityMode = LightmapsMode.NonDirectional;     // удвічі менше пам'яті
        ls.maxBounces = 2;
        ls.directSampleCount = 32;
        ls.indirectSampleCount = 256;
        ls.environmentSampleCount = 128;
        EditorUtility.SetDirty(ls);
        Lightmapping.lightingSettings = ls;

        // ---- Light Probes: сітка 5 x 2 x 3 = 30 проб по кімнаті
        var oldProbes = GameObject.Find("Light Probes");
        if (oldProbes != null) Object.DestroyImmediate(oldProbes);
        var probes = new GameObject("Light Probes").AddComponent<LightProbeGroup>();
        var pos = new System.Collections.Generic.List<Vector3>();
        float[] xs = { -3.2f, -1.5f, 0f, 1.5f, 3.2f };   // біля стін і над столами
        float[] zs = { -2.6f, 1f };                       // вхідна зона і зона столів/вікна
        float[] ys = { 0.4f, 1.2f, 2.3f };                // підлога, висота столу/рук, під стелею
        foreach (float x in xs) foreach (float z in zs) foreach (float y in ys) pos.Add(new Vector3(x, y, z));
        probes.probePositions = pos.ToArray();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Lab 9: освітлення налаштовано, далі Lab 9/2 або Lighting -> Generate Lighting");
    }

    [MenuItem("Lab 9/2. Запекти освітлення (Generate Lighting)")]
    public static void Bake()
    {
        Lightmapping.BakeAsync();
    }

    static GameObject GetOrCreate(string name, Transform parent, Vector3 pos)
    {
        GameObject go = GameObject.Find(name);
        if (go == null)
        {
            go = new GameObject(name);
            go.AddComponent<Light>();
        }
        go.transform.SetParent(parent);
        go.transform.position = pos;
        return go;
    }

    static void SetupPoint(Light l, LightmapBakeType mode, LightShadows shadows, float range, float intensity)
    {
        l.type = LightType.Point;
        l.lightmapBakeType = mode;
        l.shadows = shadows;
        l.range = range;
        l.intensity = intensity;
    }

    static void SetupSpot(Light l, LightmapBakeType mode, float angle, float range, float intensity)
    {
        l.type = LightType.Spot;
        l.lightmapBakeType = mode;
        l.shadows = LightShadows.Soft;
        l.spotAngle = angle;
        l.innerSpotAngle = angle * 0.6f;
        l.range = range;
        l.intensity = intensity;
        l.color = new Color(1f, 0.9f, 0.75f);
        l.transform.rotation = Quaternion.Euler(90f, 0f, 0f);   // світить вниз
    }

    static void MarkStatic(GameObject root, bool isStatic)
    {
        if (root == null) return;
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            GameObjectUtility.SetStaticEditorFlags(t.gameObject,
                isStatic ? StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic : 0);
    }
}
