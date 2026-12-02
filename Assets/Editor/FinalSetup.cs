using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.OpenXR;

/// <summary>
/// Фінальний проєкт: друге приміщення (кухня) з переходом, звуки взаємодії,
/// префаби, налаштування проєкту під Quest і збірка APK.
/// </summary>
public static class FinalSetup
{
    const string ScenePath = "Assets/Scenes/VRCafe.unity";
    const string FoodPack = "Assets/Models/Free Hyper Casual Street Food Pack/Prefabs/";
    const int TeleportLayer = 1 << 31;

    // ============================================================ 1. Сцена
    [MenuItem("Final/1. Кухня, звуки, префаби")]
    public static void BuildScene()
    {
        if (AssetDatabase.IsValidFolder("Assets/ThirdParty") && !AssetDatabase.IsValidFolder("Assets/Models"))
            AssetDatabase.MoveAsset("Assets/ThirdParty", "Assets/Models");
        foreach (var f in new[] { "Prefabs", "UI" })
            if (!AssetDatabase.IsValidFolder("Assets/" + f)) AssetDatabase.CreateFolder("Assets", f);

        var scene = EditorSceneManager.OpenScene(ScenePath);
        Material wall = Mat("M_Wall"), floor = Mat("M_Floor"), wood = Mat("M_Wood"), metal = Mat("M_Metal");
        Material ceramic = Ceramic();

        // ---- перехід: дверний проріз у правій стіні зали (z від -2.6 до -1.4, висота 2.2 м)
        Transform room = GameObject.Find("Room").transform;
        var oldWall = room.Find("Wall_Right");
        if (oldWall != null) Object.DestroyImmediate(oldWall.gameObject);
        foreach (var n in new[] { "Wall_Right_A", "Wall_Right_B", "Wall_Right_Top" })
        { var o = room.Find(n); if (o != null) Object.DestroyImmediate(o.gameObject); }
        Static(Box("Wall_Right_A", room, new Vector3(4.1f, 1.5f, -3.05f), new Vector3(0.2f, 3f, 0.9f), wall));
        Static(Box("Wall_Right_B", room, new Vector3(4.1f, 1.5f, 1.05f), new Vector3(0.2f, 3f, 4.9f), wall));
        Static(Box("Wall_Right_Top", room, new Vector3(4.1f, 2.6f, -2.0f), new Vector3(0.2f, 0.8f, 1.2f), wall));

        // ---- кухня 6 x 5 м за правою стіною
        var oldK = GameObject.Find("Kitchen");
        if (oldK != null) Object.DestroyImmediate(oldK);
        Transform kitchen = new GameObject("Kitchen").transform;
        Transform kRoom = new GameObject("Room").transform; kRoom.SetParent(kitchen);
        Static(Box("Floor", kRoom, new Vector3(7.2f, -0.05f, -1f), new Vector3(6.2f, 0.1f, 5.2f), floor));
        Static(Box("Ceiling", kRoom, new Vector3(7.2f, 3.05f, -1f), new Vector3(6.2f, 0.1f, 5.2f), wall));
        Static(Box("Wall_Back", kRoom, new Vector3(7.2f, 1.5f, -3.6f), new Vector3(6.4f, 3f, 0.2f), wall));
        Static(Box("Wall_Front", kRoom, new Vector3(7.2f, 1.5f, 1.6f), new Vector3(6.4f, 3f, 0.2f), wall));
        Static(Box("Wall_Far", kRoom, new Vector3(10.3f, 1.5f, -1f), new Vector3(0.2f, 3f, 5.4f), wall));

        Transform kFurn = new GameObject("Furniture").transform; kFurn.SetParent(kitchen);
        Static(Box("Kitchen_Counter", kFurn, new Vector3(9.7f, 0.45f, -1f), new Vector3(0.8f, 0.9f, 3.6f), wood));
        Static(Box("Kitchen_Counter_Top", kFurn, new Vector3(9.7f, 0.92f, -1f), new Vector3(0.85f, 0.04f, 3.7f), metal));
        Static(Box("Fridge", kFurn, new Vector3(8.8f, 1f, 1.1f), new Vector3(0.8f, 2f, 0.7f), ceramic));
        Static(Box("Shelf", kFurn, new Vector3(5.2f, 1.6f, 1.38f), new Vector3(1.6f, 0.04f, 0.35f), wood));

        // ---- нові моделі страв (6 шт.), разом у проєкті 12 різних моделей
        Transform kFood = new GameObject("Food").transform; kFood.SetParent(kitchen);
        Model(FoodPack + "F_Europe_Pasta.prefab", "Pasta", kFood, new Vector3(9.7f, 0.94f, -2.2f), 0.2f);
        Model(FoodPack + "F_Europe_Bakery_Waffles.prefab", "Waffles", kFood, new Vector3(9.7f, 0.94f, -1.5f), 0.16f);
        Model(FoodPack + "F_Asia_Dumplings.prefab", "Dumplings", kFood, new Vector3(9.7f, 0.94f, -0.8f), 0.15f);
        Model(FoodPack + "F_Europe_Bakery_French_Baguette_Half.prefab", "Baguette", kFood, new Vector3(9.7f, 0.94f, 0f), 0.3f);
        Model(FoodPack + "F_Latin_Corn.prefab", "Corn", kFood, new Vector3(5.0f, 1.62f, 1.38f), 0.18f);
        Model(FoodPack + "F_Europe_Pizza_Pepperoni.prefab", "Pizza_Pepperoni", kFood, new Vector3(5.5f, 1.62f, 1.38f), 0.3f);
        var fryer = Box("Fryer", kFood, new Vector3(9.7f, 1.09f, 0.6f), new Vector3(0.5f, 0.3f, 0.5f), metal);

        // ---- світло кухні
        Transform lights = GameObject.Find("Lights").transform;
        var oldL = GameObject.Find("Lamp_Kitchen");
        if (oldL != null) Object.DestroyImmediate(oldL);
        var lamp = new GameObject("Lamp_Kitchen").AddComponent<Light>();
        lamp.transform.SetParent(lights);
        lamp.transform.position = new Vector3(7.2f, 2.8f, -1f);
        lamp.type = LightType.Point;
        lamp.lightmapBakeType = LightmapBakeType.Baked;
        lamp.shadows = LightShadows.Soft;
        lamp.range = 6f;
        lamp.intensity = 1.6f;
        lamp.color = new Color(1f, 0.95f, 0.85f);

        // ---- Light Probes кухні: 4 x 3 x 2 = 24 проби (зальну групу перейменовую для ясності)
        var hallProbes = GameObject.Find("Light Probes");
        if (hallProbes != null && hallProbes.transform.parent == null) hallProbes.name = "Light Probes (Hall)";
        var probes = new GameObject("Light Probes").AddComponent<LightProbeGroup>();
        probes.transform.SetParent(kitchen);
        var pos = new List<Vector3>();
        foreach (float x in new[] { 4.6f, 6.2f, 7.8f, 9.3f })
            foreach (float z in new[] { -2.9f, -1f, 0.9f })
                foreach (float y in new[] { 0.4f, 1.3f })
                    pos.Add(new Vector3(x, y, z));
        probes.probePositions = pos.ToArray();

        // ---- телепорт: префаб зони, 2 нові зони на кухні
        Transform zones = GameObject.Find("Teleport Zones").transform;
        GameObject zonePrefab = ZonePrefab(zones);
        foreach (var n in new[] { "Zone_Kitchen_Door", "Zone_Kitchen_Counter" })
        { var o = zones.Find(n); if (o != null) Object.DestroyImmediate(o.gameObject); }
        ZoneInstance(zonePrefab, zones, "Zone_Kitchen_Door", new Vector3(5.0f, 0.01f, -2.0f), new Vector3(1.4f, 0.02f, 1.6f));
        ZoneInstance(zonePrefab, zones, "Zone_Kitchen_Counter", new Vector3(8.7f, 0.01f, -1.4f), new Vector3(1.0f, 0.02f, 2.2f));

        // ---- 3D-звук кухні: фритюр
        var sizzle = fryer.AddComponent<AudioSource>();
        sizzle.clip = Clip("fryer_sizzle.wav");
        sizzle.loop = true;
        sizzle.playOnAwake = true;
        sizzle.volume = 0.2f;
        sizzle.spatialBlend = 1f;
        sizzle.rolloffMode = AudioRolloffMode.Logarithmic;
        sizzle.minDistance = 1.5f;
        sizzle.maxDistance = 12f;
        sizzle.dopplerLevel = 0f;
        Import("fryer_sizzle.wav", AudioClipLoadType.CompressedInMemory, 0.8f);
        Import("grab_pop.wav", AudioClipLoadType.DecompressOnLoad, 0.9f);
        Import("drop_thud.wav", AudioClipLoadType.DecompressOnLoad, 0.9f);

        // ---- звуки захоплення/падіння страв
        foreach (var grab in Object.FindObjectsByType<XRGrabInteractable>(FindObjectsSortMode.None))
        {
            var go = grab.gameObject;
            var src = go.GetComponent<AudioSource>();
            if (src == null) src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 1f;
            src.rolloffMode = AudioRolloffMode.Logarithmic;
            src.minDistance = 1f;
            src.maxDistance = 10f;
            var fs = go.GetComponent<FoodSounds>();
            if (fs == null)
            {
                fs = go.AddComponent<FoodSounds>();
                UnityEventTools.AddVoidPersistentListener(grab.selectEntered, new UnityAction(fs.PlayGrab));
            }
            var so = new SerializedObject(fs);
            so.FindProperty("grabClip").objectReferenceValue = Clip("grab_pop.wav");
            so.FindProperty("dropClip").objectReferenceValue = Clip("drop_thud.wav");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---- інформаційні панелі: префаб InfoStation, по одній у кожному приміщенні
        var oldUi = GameObject.Find("UI").transform;
        foreach (var n in new[] { "Wall Info Button Canvas", "Info Panel Canvas", "Info Station (Hall)", "Info Station (Kitchen)" })
        { var o = oldUi.Find(n); if (o != null) Object.DestroyImmediate(o.gameObject); }
        GameObject hall = InfoStation("Info Station (Hall)", oldUi, new Vector3(-3.98f, 0, 1.0f), Quaternion.Euler(0, -90, 0),
            "Зала кафе",
            "Піца «Маргарита» — 180 грн\nБургер класичний — 140 грн\nХот-дог — 90 грн\n" +
            "Тако — 120 грн\nПончик шоколадний — 45 грн\nКава — 50 грн\n\nПрацюємо щодня 9:00–22:00");
        GameObject stationPrefab = PrefabUtility.SaveAsPrefabAssetAndConnect(hall, "Assets/UI/InfoStation.prefab", InteractionMode.AutomatedAction);
        var kitchenStation = (GameObject)PrefabUtility.InstantiatePrefab(stationPrefab, oldUi);
        kitchenStation.name = "Info Station (Kitchen)";
        kitchenStation.transform.SetPositionAndRotation(new Vector3(6.0f, 0, -3.48f), Quaternion.Euler(0, 180, 0));
        SetTexts(kitchenStation, "i  Кухня", "Кухня",
            "Тут готують страви для зали:\nпасту, вафлі, пельмені, багети.\n\n" +
            "Фритюрниця — праворуч на столі.\nХолодильник — біля дверей.\n\nВхід лише для персоналу :)");

        // ---- меблі зали як префаби
        PrefabFromFirst("Table_1", new[] { "Table_2" }, "Assets/Prefabs/Table.prefab");
        PrefabFromFirst("Chair_1", new[] { "Chair_2", "Chair_3", "Chair_4" }, "Assets/Prefabs/Chair.prefab");
        var t = GameObject.Find("Table_2");
        if (t != null && kFurn.Find("Prep_Table") == null)
        {
            var prep = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Table.prefab"), kFurn);
            prep.name = "Prep_Table";
            prep.transform.position = new Vector3(6.8f, 0, -1.2f);
        }

        // ---- риг: Tracking Origin = Floor; промінь телепорту не натискає UI
        var origin = Object.FindAnyObjectByType<XROrigin>();
        origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Floor;
        EditorUtility.SetDirty(origin);
        foreach (var ray in Object.FindObjectsByType<XRRayInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (ray.name.Contains("Teleport")) { ray.enableUIInteraction = false; EditorUtility.SetDirty(ray); }

        // ---- заголовок меню
        foreach (var txt in Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (txt.name == "Title" && txt.transform.parent.name == "Background")
                txt.text = "Віртуальний тур: кафе «Піцерія»";

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Final: сцену доповнено. Далі Final/2 і Lighting -> Generate Lighting");
    }

    // ============================================================ 2. Налаштування проєкту
    [MenuItem("Final/2. Налаштування під Quest")]
    public static void ProjectSettings()
    {
        // OpenXR: Meta Quest Support увімкнено, трекінг рук не використовуємо
        foreach (var group in new[] { BuildTargetGroup.Android, BuildTargetGroup.Standalone })
        {
            var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
            if (settings == null) continue;
            foreach (var f in settings.GetFeatures())
            {
                string type = f.GetType().Name;
                if (group == BuildTargetGroup.Android && type == "MetaQuestFeature") f.enabled = true;
                if (type == "MetaHandTrackingDataSourceFeature") f.enabled = false;   // руки не використовуємо
                EditorUtility.SetDirty(f);
            }
        }

        // Player Settings за інструкцією
        PlayerSettings.productName = "VR Tour Oshurko";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.chnu.vrtour.oshurko");
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.colorSpace = ColorSpace.Linear;
        EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
        EditorUserBuildSettings.development = false;
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

        // зайві файли шаблону URP
        foreach (var path in new[] { "Assets/TutorialInfo", "Assets/Readme.asset", "Assets/Scenes/SampleScene.unity" })
            if (AssetDatabase.LoadMainAssetAtPath(path) != null || AssetDatabase.IsValidFolder(path))
                AssetDatabase.DeleteAsset(path);

        AssetDatabase.SaveAssets();
        Debug.Log("Final: налаштування проєкту застосовано");
    }

    // ============================================================ 4. Кнопка "Звук"
    [MenuItem("Final/4. Кнопка звуку: всі приміщення")]
    public static void SoundButton()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var toggle = Object.FindAnyObjectByType<SoundToggle>(FindObjectsInactive.Include);
        var looping = new List<AudioSource>();
        foreach (var src in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (src.loop) looping.Add(src);   // фон і точкові джерела; кліки - не петлі

        var so = new SerializedObject(toggle);
        var arr = so.FindProperty("sources");
        arr.arraySize = looping.Count;
        for (int i = 0; i < looping.Count; i++)
            arr.GetArrayElementAtIndex(i).objectReferenceValue = looping[i];
        so.FindProperty("label").objectReferenceValue =
            GameObject.Find("Button_Sound").GetComponentInChildren<Text>();
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Final: кнопка звуку керує " + looping.Count + " джерелами");
    }

    // ============================================================ 3. Збірка
    [MenuItem("Final/3. Зібрати APK")]
    public static void BuildApk()
    {
        System.IO.Directory.CreateDirectory("Builds");
        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Builds/VRTour_Oshurko_v1.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        var report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Final: збірка " + report.summary.result + ", " + report.summary.totalSize / (1024 * 1024) + " МБ, " + report.summary.totalTime);
    }

    // ------------------------------------------------------------ допоміжні методи
    static Material Mat(string n) => AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/" + n + ".mat");
    static AudioClip Clip(string f) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/" + f);

    static Material Ceramic()
    {
        const string path = "Assets/Materials/M_Ceramic.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Mat("M_Wood"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", new Color(0.92f, 0.93f, 0.95f));
        m.SetFloat("_Metallic", 0f);
        m.SetFloat("_Smoothness", 0.9f);   // глянцева емаль холодильника
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static GameObject Static(GameObject go)
    {
        GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic);
        return go;
    }

    // Ставить модель так, щоб найбільший розмір дорівнював sizeMeters, а низ стояв на pos.y
    static void Model(string path, string name, Transform parent, Vector3 pos, float sizeMeters)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.name = name;
        go.transform.position = Vector3.zero;
        go.transform.localScale = Vector3.one;
        Bounds b = GetBounds(go);
        float k = sizeMeters / Mathf.Max(b.size.x, b.size.y, b.size.z);
        go.transform.localScale = Vector3.one * k;
        b = GetBounds(go);
        go.transform.position = new Vector3(pos.x - b.center.x, pos.y - b.min.y, pos.z - b.center.z);
        var foodMat = Mat("M_FoodAtlas");
        foreach (var r in go.GetComponentsInChildren<Renderer>()) r.sharedMaterial = foodMat;
    }

    static Bounds GetBounds(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static GameObject ZonePrefab(Transform zones)
    {
        const string path = "Assets/Prefabs/TeleportZone.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab != null) return prefab;

        // префаб з першої зони, решту зон зали замінюю на його екземпляри
        Transform first = zones.Find("Zone_Entrance");
        prefab = PrefabUtility.SaveAsPrefabAsset(first.gameObject, path);
        foreach (Transform z in new List<Transform>(zones.GetComponentsInChildren<Transform>()))
        {
            if (z == zones || z.GetComponent<TeleportationArea>() == null) continue;
            ZoneInstance(prefab, zones, z.name, z.position, z.localScale);
            Object.DestroyImmediate(z.gameObject);
        }
        return prefab;
    }

    static void ZoneInstance(GameObject prefab, Transform parent, string name, Vector3 pos, Vector3 scale)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<TeleportationArea>().interactionLayers = TeleportLayer;
    }

    static void PrefabFromFirst(string firstName, string[] others, string path)
    {
        var first = GameObject.Find(firstName);
        if (first == null || PrefabUtility.IsPartOfPrefabInstance(first)) return;
        var prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(first, path, InteractionMode.AutomatedAction);
        foreach (var n in others)
        {
            var o = GameObject.Find(n);
            if (o == null) continue;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, o.transform.parent);
            inst.name = n;
            inst.transform.SetPositionAndRotation(o.transform.position, o.transform.rotation);
            Object.DestroyImmediate(o);
        }
    }

    // ---- станція: кнопка на стіні + панель поруч (обидва Canvas у World Space)
    static GameObject InfoStation(string name, Transform parent, Vector3 pos, Quaternion rot, string title, string body)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent);
        root.transform.SetPositionAndRotation(pos, rot);
        var click = Clip("switch_click.wav");

        Canvas btnCanvas = UiCanvas("Button Canvas", root.transform, new Vector3(0, 1.4f, 0), 300, 120, click);
        Button btn = UiButton("Button_Info", btnCanvas.transform, "i  " + title, Vector2.zero, new Vector2(300, 120), btnCanvas.GetComponent<UIClickSound>());

        Canvas panelCanvas = UiCanvas("Panel Canvas", root.transform, new Vector3(1.3f, 1.5f, 0.01f), 700, 560, click);
        var info = panelCanvas.gameObject.AddComponent<InfoPanel>();
        var panel = new GameObject("Info Panel", typeof(RectTransform));
        panel.transform.SetParent(panelCanvas.transform, false);
        ((RectTransform)panel.transform).sizeDelta = new Vector2(700, 560);
        panel.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
        UiText("Title", panel.transform, title, 54, FontStyle.Bold, new Vector2(0, 220), new Vector2(560, 80));
        UiText("Body", panel.transform, body, 36, FontStyle.Normal, new Vector2(0, -10), new Vector2(640, 380));
        Button close = UiButton("Button_Close", panel.transform, "X", new Vector2(300, 230), new Vector2(70, 70), panelCanvas.GetComponent<UIClickSound>());
        info.panel = panel;
        UnityEventTools.AddPersistentListener(btn.onClick, new UnityAction(info.Toggle));
        UnityEventTools.AddPersistentListener(close.onClick, new UnityAction(info.Close));
        return root;
    }

    static void SetTexts(GameObject station, string buttonText, string title, string body)
    {
        foreach (var t in station.GetComponentsInChildren<Text>(true))
        {
            if (t.transform.parent.name == "Button_Info") t.text = buttonText;
            else if (t.name == "Title") t.text = title;
            else if (t.name == "Body") t.text = body;
            PrefabUtility.RecordPrefabInstancePropertyModifications(t);
        }
    }

    static Canvas UiCanvas(string name, Transform parent, Vector3 localPos, float w, float h, AudioClip click)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10;
        go.AddComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>();
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = new Vector2(w, h);
        rt.localScale = Vector3.one * 0.001f;
        rt.localPosition = localPos;
        var src = go.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.spatialBlend = 1f;
        go.AddComponent<UIClickSound>().clickClip = click;
        return canvas;
    }

    static Text UiText(string name, Transform parent, string text, int size, FontStyle style, Vector2 pos, Vector2 box)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = box;
        var t = go.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = text;
        t.fontSize = size;
        t.fontStyle = style;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.raycastTarget = false;
        return t;
    }

    static Button UiButton(string name, Transform parent, string text, Vector2 pos, Vector2 size, UIClickSound sound)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var img = go.AddComponent<Image>();
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var cb = btn.colors;
        cb.normalColor = new Color(0.25f, 0.32f, 0.5f);
        cb.highlightedColor = new Color(0.35f, 0.55f, 0.9f);
        cb.pressedColor = new Color(0.2f, 0.75f, 0.4f);
        cb.selectedColor = cb.normalColor;
        cb.fadeDuration = 0.1f;
        btn.colors = cb;
        UiText("Text", go.transform, text, 42, FontStyle.Bold, Vector2.zero, size);
        UnityEventTools.AddPersistentListener(btn.onClick, new UnityAction(sound.PlayClick));
        return btn;
    }

    static void Import(string file, AudioClipLoadType loadType, float quality)
    {
        var imp = (AudioImporter)AssetImporter.GetAtPath("Assets/Audio/" + file);
        if (imp == null) return;
        imp.forceToMono = true;
        var s = imp.defaultSampleSettings;
        s.loadType = loadType;
        s.compressionFormat = AudioCompressionFormat.Vorbis;
        s.quality = quality;
        imp.defaultSampleSettings = s;
        imp.SaveAndReimport();
    }
}
