using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Attachment;

/// <summary>
/// ЛР7: додає в сцену кафе взаємодію через XR Interaction Toolkit.
///  - XR Origin (XR Rig) з інтеракторами замість OVRCameraRig;
///  - Direct: піца, бургер, хот-дог (XR Grab Interactable + Rigidbody + Collider);
///  - Ray: дві лампи і табличка (XR Simple Interactable + RayActivatable);
///  - Socket: підставка, на яку ставиться тільки піца (TagSocketInteractor).
/// </summary>
public static class Lab7Setup
{
    const string ScenePath = "Assets/Scenes/VRCafe.unity";
    const string RigPath = "Assets/Samples/XR Interaction Toolkit/3.6.0/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";

    [MenuItem("Lab 7/Додати взаємодію")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        AddTag("Pizza");

        // ---- VR-риг: XR Origin замість OVRCameraRig
        var oldRig = GameObject.Find("OVRCameraRig");
        if (oldRig != null) Object.DestroyImmediate(oldRig);
        if (GameObject.Find("XR Origin (XR Rig)") == null)
        {
            var rig = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(RigPath));
            rig.transform.position = new Vector3(0, 0, -2.3f);
        }
        if (Object.FindAnyObjectByType<XRInteractionManager>() == null)
            new GameObject("XR Interaction Manager").AddComponent<XRInteractionManager>();

        // ---- Direct Interaction: 3 страви, які можна брати й кидати
        Grab("Pizza", true);
        Grab("Burger", false);
        Grab("Hotdog", false);
        GameObject.Find("Pizza").tag = "Pizza";

        // ---- Ray Interaction: 3 об'єкти для дистанційної активації
        var interactive = GameObject.Find("Interactive") ?? new GameObject("Interactive");
        RayTarget("Lamp_1_Shade", PrimitiveType.Sphere, new Vector3(-1.5f, 2.8f, 1f), Vector3.one * 0.3f,
                  GameObject.Find("Lamp_1").GetComponent<Light>(), interactive.transform);
        RayTarget("Lamp_2_Shade", PrimitiveType.Sphere, new Vector3(1.5f, 2.8f, 1f), Vector3.one * 0.3f,
                  GameObject.Find("Lamp_2").GetComponent<Light>(), interactive.transform);
        RayTarget("Open_Sign", PrimitiveType.Cube, new Vector3(3.97f, 1.8f, 0f), new Vector3(0.05f, 0.4f, 0.8f),
                  null, interactive.transform);

        // ---- Socket Interaction: підставка для піци
        Socket();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Lab 7: взаємодію додано");
    }

    static void Grab(string name, bool attachPoint)
    {
        GameObject go = GameObject.Find(name);

        // Габарити моделі до зміни колайдерів
        Bounds b = new Bounds(go.transform.position, Vector3.zero);
        foreach (var r in go.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
        foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);

        var box = go.AddComponent<BoxCollider>();
        Vector3 s = go.transform.lossyScale;
        // Зона попадання трохи більша за модель (мін. 20 см), щоб легше навести промінь;
        // низ колайдера лишається на столі
        Vector3 size = Vector3.Max(b.size, Vector3.one * 0.2f);
        Vector3 center = new Vector3(b.center.x, b.min.y + size.y / 2f, b.center.z);
        box.center = go.transform.InverseTransformPoint(center);
        box.size = new Vector3(size.x / s.x, size.y / s.y, size.z / s.z);

        var grab = go.GetComponent<XRGrabInteractable>();
        if (grab == null) grab = go.AddComponent<XRGrabInteractable>();
        grab.colliders.Clear();
        grab.colliders.Add(box);
        grab.movementType = XRBaseInteractable.MovementType.VelocityTracking;
        grab.throwOnDetach = true;

        // Підсвічування при наведенні
        var hl = go.GetComponent<HoverHighlight>();
        if (hl == null)
        {
            hl = go.AddComponent<HoverHighlight>();
            UnityEventTools.AddVoidPersistentListener(grab.hoverEntered, new UnityAction(hl.OnHoverEnter));
            UnityEventTools.AddVoidPersistentListener(grab.hoverExited, new UnityAction(hl.OnHoverExit));
        }

        var rb = go.GetComponent<Rigidbody>();
        rb.mass = 0.3f;
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // не пролітає крізь стіни

        // Взята здалеку страва підлітає до руки, а не висить на кінці променя
        grab.farAttachMode = InteractableFarAttachMode.Near;

        if (go.GetComponent<KeepInRoom>() == null) go.AddComponent<KeepInRoom>();

        if (attachPoint)
        {
            // Точка, за яку тримаємо піцу - центр
            Transform attach = go.transform.Find("AttachPoint") ?? new GameObject("AttachPoint").transform;
            attach.SetParent(go.transform, false);
            attach.position = b.center;
            attach.rotation = go.transform.rotation;
            grab.attachTransform = attach;
        }
        else
        {
            grab.useDynamicAttach = true; // береться там, де торкнулись
        }
    }

    static void RayTarget(string name, PrimitiveType type, Vector3 pos, Vector3 size, Light light, Transform parent)
    {
        var old = GameObject.Find(name);
        if (old != null) Object.DestroyImmediate(old);

        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = size;
        var rend = go.GetComponent<Renderer>();
        rend.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Wall.mat");
        rend.shadowCastingMode = ShadowCastingMode.Off;

        // Зона попадання більша за видимий об'єкт
        var col = go.GetComponent<Collider>();
        if (col is SphereCollider sc) sc.radius = 1.5f;      // куля 30 см -> зона ~90 см
        if (col is BoxCollider bc) bc.size = new Vector3(1f, 2f, 1.5f);

        var target = go.AddComponent<RayActivatable>();
        target.targetLight = light;
        if (light == null) // табличка: зелена - відчинено, червона - зачинено
        {
            target.onColor = new Color(0.2f, 0.8f, 0.3f);
            target.offColor = new Color(0.8f, 0.2f, 0.2f);
        }

        var simple = go.AddComponent<XRSimpleInteractable>();
        UnityEventTools.AddVoidPersistentListener(simple.hoverEntered, new UnityAction(target.OnHoverEnter));
        UnityEventTools.AddVoidPersistentListener(simple.hoverExited, new UnityAction(target.OnHoverExit));
        UnityEventTools.AddVoidPersistentListener(simple.selectEntered, new UnityAction(target.Toggle));
    }

    static void Socket()
    {
        GameObject stand = GameObject.Find("Pizza_Stand");
        Bounds b = new Bounds(stand.transform.position, Vector3.zero);
        foreach (var r in stand.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);

        var old = GameObject.Find("Pizza_Socket");
        if (old != null) Object.DestroyImmediate(old);

        GameObject socket = new GameObject("Pizza_Socket");
        socket.transform.position = new Vector3(b.center.x, b.max.y + 0.03f, b.center.z);
        socket.transform.SetParent(stand.transform, true);

        var col = socket.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.2f / Mathf.Max(socket.transform.lossyScale.x, 0.0001f);

        Transform attach = new GameObject("SocketAttach").transform;
        attach.SetParent(socket.transform, false);

        var s = socket.AddComponent<TagSocketInteractor>();
        s.acceptedTag = "Pizza";
        s.attachTransform = attach;
        s.showInteractableHoverMeshes = true;
        s.socketActive = true;
    }

    static void AddTag(string tag)
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = tm.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tm.ApplyModifiedProperties();
    }
}
