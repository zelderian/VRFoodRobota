using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// ЛР6: проста VR-сцена кафе (одна кімната).
// Масштаб: 1 unit = 1 метр. Гравець стоїть на підлозі (y = 0), висоту голови дає шолом.
public static class VRCafeSetup
{
    const string ScenePath = "Assets/Scenes/VRCafe.unity";
    const string Mats = "Assets/Materials/";
    const string FoodPack = "Assets/ThirdParty/Free Hyper Casual Street Food Pack/";
    const string PizzaPack = "Assets/ThirdParty/Pizza/";
    const string MetaPrefabs = "Packages/com.meta.xr.sdk.core/Prefabs/";

    [MenuItem("Lab 6/1. Перемкнути платформу на Android")]
    static void SwitchToAndroid()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
    }

    [MenuItem("Lab 6/2. Побудувати сцену кафе")]
    static void BuildScene()
    {
        // прибираємо файли від попередньої версії сцени
        AssetDatabase.DeleteAsset("Assets/Textures");
        foreach (string old in new[] { "M_Ceiling", "M_DarkWood", "M_FloorTiles", "M_Lamp", "M_Neon", "M_Ceramic", "M_Steel" })
            AssetDatabase.DeleteAsset(Mats + old + ".mat");

        // ---- матеріали
        Material floor = Lit("M_Floor", new Color(0.55f, 0.5f, 0.45f), 0f, 0.2f);   // матова підлога
        Material wall = Lit("M_Wall", new Color(0.9f, 0.87f, 0.8f), 0f, 0.1f);      // матові стіни
        Material wood = Lit("M_Wood", new Color(0.45f, 0.3f, 0.18f), 0f, 0.4f);     // дерево
        Material metal = Lit("M_Metal", new Color(0.8f, 0.8f, 0.82f), 1f, 0.8f);    // метал, блищить
        Material glass = Lit("M_Glass", new Color(0.8f, 0.9f, 1f, 0.2f), 0f, 0.9f); // скло
        MakeTransparent(glass);

        Material pizza = Lit("M_Pizza", Color.white, 0f, 0.25f);                    // текстура + normal map з пака
        pizza.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(PizzaPack + "Textures/Pizza_Albedo.tga"));
        pizza.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(PizzaPack + "Textures/Pizza_Normals.tga"));
        pizza.EnableKeyword("_NORMALMAP");

        Material food = Lit("M_FoodAtlas", Color.white, 0f, 0.3f);                 // текстура пака страв
        food.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(FoodPack + "Textures/streetFood_BC.png"));
        AssetDatabase.SaveAssets();

        // ---- нова сцена, Main Camera видаляємо (її замінить OVRCameraRig)
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Object.DestroyImmediate(GameObject.Find("Main Camera"));

        Transform room = new GameObject("Room").transform;
        Transform furniture = new GameObject("Furniture").transform;
        Transform foodGroup = new GameObject("Food").transform;
        Transform lights = new GameObject("Lights").transform;

        // ---- кімната 8 x 7 м, висота 3 м
        Box("Floor", room, new Vector3(0, -0.05f, 0), new Vector3(8, 0.1f, 7), floor);
        Box("Ceiling", room, new Vector3(0, 3.05f, 0), new Vector3(8, 0.1f, 7), wall);
        Box("Wall_Back", room, new Vector3(0, 1.5f, -3.6f), new Vector3(8.4f, 3, 0.2f), wall);
        Box("Wall_Left", room, new Vector3(-4.1f, 1.5f, 0), new Vector3(0.2f, 3, 7), wall);
        Box("Wall_Right", room, new Vector3(4.1f, 1.5f, 0), new Vector3(0.2f, 3, 7), wall);
        // передня стіна з вікном 2 x 1.2 м посередині
        Box("Wall_Front_L", room, new Vector3(-2.55f, 1.5f, 3.6f), new Vector3(3.3f, 3, 0.2f), wall);
        Box("Wall_Front_R", room, new Vector3(2.55f, 1.5f, 3.6f), new Vector3(3.3f, 3, 0.2f), wall);
        Box("Wall_Front_Bottom", room, new Vector3(0, 0.5f, 3.6f), new Vector3(1.8f, 1, 0.2f), wall);
        Box("Wall_Front_Top", room, new Vector3(0, 2.6f, 3.6f), new Vector3(1.8f, 0.8f, 0.2f), wall);
        Box("Window", room, new Vector3(0, 1.6f, 3.6f), new Vector3(1.8f, 1.2f, 0.02f), glass);

        // ---- меблі: стіл 0.75 м, стілець 0.45 м, стійка 1 м
        Table("Table_1", furniture, new Vector3(-1.5f, 0, 1f), wood, metal);
        Table("Table_2", furniture, new Vector3(1.5f, 0, 1f), wood, metal);
        Chair("Chair_1", furniture, new Vector3(-1.5f, 0, 0.35f), 0, wood);
        Chair("Chair_2", furniture, new Vector3(-1.5f, 0, 1.65f), 180, wood);
        Chair("Chair_3", furniture, new Vector3(1.5f, 0, 0.35f), 0, wood);
        Chair("Chair_4", furniture, new Vector3(1.5f, 0, 1.65f), 180, wood);
        Box("Counter", furniture, new Vector3(-3.4f, 0.5f, -1f), new Vector3(0.6f, 1f, 2.5f), wood);
        Box("Counter_Top", furniture, new Vector3(-3.4f, 1.02f, -1f), new Vector3(0.7f, 0.04f, 2.6f), metal);

        // ---- 6 готових моделей (розмір у метрах)
        Model(PizzaPack + "Prefab/Pizza.prefab", "Pizza", foodGroup, new Vector3(-1.5f, 0.75f, 1f), 0.3f, pizza);
        Model(FoodPack + "Prefabs/F_Europe_Burger_Hamburger.prefab", "Burger", foodGroup, new Vector3(1.35f, 0.75f, 1f), 0.11f, food);
        Model(FoodPack + "Prefabs/F_Europe_Hotdog_Hotdog_Classic.prefab", "Hotdog", foodGroup, new Vector3(1.65f, 0.75f, 1.05f), 0.18f, food);
        Model(FoodPack + "Prefabs/F_Europe_Bakery_Donut_Chocolate.prefab", "Donut", foodGroup, new Vector3(-3.4f, 1.04f, -0.3f), 0.09f, food);
        Model(FoodPack + "Prefabs/F_Latin_Taco_Classic.prefab", "Taco", foodGroup, new Vector3(-3.4f, 1.04f, -0.8f), 0.15f, food);
        Model(PizzaPack + "Stand/Mesh/Stand.obj", "Pizza_Stand", foodGroup, new Vector3(-3.4f, 1.04f, -1.6f), 0.35f, metal);

        // ---- світло: сонце + 2 лампи
        GameObject sun = GameObject.Find("Directional Light");
        sun.transform.SetParent(lights);
        sun.transform.rotation = Quaternion.Euler(40, 200, 0);
        PointLight("Lamp_1", lights, new Vector3(-1.5f, 2.8f, 1f));
        PointLight("Lamp_2", lights, new Vector3(1.5f, 2.8f, 1f));

        // ---- гравець: OVRCameraRig на підлозі, дивиться на столи
        var rigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MetaPrefabs + "OVRCameraRig.prefab");
        var rig = (GameObject)PrefabUtility.InstantiatePrefab(rigPrefab, scene);
        rig.transform.position = new Vector3(0, 0, -2.3f);

        // моделі контролерів (LTouch = 1, RTouch = 2)
        var controller = AssetDatabase.LoadAssetAtPath<GameObject>(MetaPrefabs + "OVRControllerPrefab.prefab");
        AddController(rig, "LeftControllerAnchor", controller, 1);
        AddController(rig, "RightControllerAnchor", controller, 2);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("[Lab6] Сцену збережено: " + ScenePath);
    }

    // ------------------------------------------------------------ допоміжні методи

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

    static void Table(string name, Transform parent, Vector3 pos, Material top, Material leg)
    {
        Transform t = new GameObject(name).transform;
        t.SetParent(parent);
        t.position = pos;
        Box("Top", t, pos + new Vector3(0, 0.73f, 0), new Vector3(0.9f, 0.04f, 0.9f), top);
        Box("Leg", t, pos + new Vector3(0, 0.36f, 0), new Vector3(0.08f, 0.72f, 0.08f), leg);
    }

    static void Chair(string name, Transform parent, Vector3 pos, float rotY, Material mat)
    {
        Transform c = new GameObject(name).transform;
        c.SetParent(parent);
        c.position = pos;
        Box("Seat", c, pos + new Vector3(0, 0.45f, 0), new Vector3(0.42f, 0.05f, 0.42f), mat);
        Box("Leg", c, pos + new Vector3(0, 0.22f, 0), new Vector3(0.06f, 0.44f, 0.06f), mat);
        Box("Back", c, pos + new Vector3(0, 0.7f, -0.19f), new Vector3(0.42f, 0.45f, 0.04f), mat);
        c.rotation = Quaternion.Euler(0, rotY, 0);
    }

    // Ставить модель так, щоб її найбільший розмір дорівнював sizeMeters, а низ стояв на pos.y
    static void Model(string path, string name, Transform parent, Vector3 pos, float sizeMeters, Material mat)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = Vector3.zero;

        foreach (Renderer r in go.GetComponentsInChildren<Renderer>())
            r.sharedMaterial = mat;

        Bounds b = GetBounds(go);
        float size = Mathf.Max(b.size.x, b.size.y, b.size.z);
        go.transform.localScale = Vector3.one * (sizeMeters / size);

        b = GetBounds(go);
        go.transform.position = new Vector3(pos.x - b.center.x, pos.y - b.min.y, pos.z - b.center.z);
    }

    static Bounds GetBounds(GameObject go)
    {
        Renderer[] rs = go.GetComponentsInChildren<Renderer>();
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static void PointLight(string name, Transform parent, Vector3 pos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.range = 5;
        l.intensity = 1.5f;
    }

    static void AddController(GameObject rig, string anchor, GameObject prefab, int controllerType)
    {
        foreach (Transform t in rig.GetComponentsInChildren<Transform>())
        {
            if (t.name != anchor) continue;
            GameObject c = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            c.transform.SetParent(t, false);
            foreach (Component comp in c.GetComponents<Component>())
            {
                if (comp.GetType().Name != "OVRControllerHelper") continue;
                var so = new SerializedObject(comp);
                so.FindProperty("m_controller").intValue = controllerType;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }

    static Material Lit(string name, Color color, float metallic, float smoothness)
    {
        string path = Mats + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.shader = Shader.Find("Universal Render Pipeline/Lit");
        m.SetColor("_BaseColor", color);
        m.SetTexture("_BaseMap", null);
        m.SetTexture("_BumpMap", null);
        m.DisableKeyword("_NORMALMAP");
        m.SetFloat("_Metallic", metallic);
        m.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(m);
        return m;
    }

    static void MakeTransparent(Material m)
    {
        m.SetFloat("_Surface", 1);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0);
        m.SetOverrideTag("RenderType", "Transparent");
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(m);
    }
}
