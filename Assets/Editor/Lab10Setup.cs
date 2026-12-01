using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// ЛР10: звук у кафе.
///  - Audio Listener лише на Main Camera VR-ригу;
///  - амбієнт кафе (2D, петля);
///  - 3D-джерела: кавомашина на прилавку і радіо на правій стіні (Logarithmic, Min/Max Distance);
///  - клік вимикача на лампах і табличці;
///  - налаштування імпорту під Quest (Mono, Load Type за довжиною, Vorbis);
///  - Audio Reverb Zone на всю кімнату.
/// </summary>
public static class Lab10Setup
{
    const string ScenePath = "Assets/Scenes/VRCafe.unity";
    const string AudioDir = "Assets/Audio/";

    [MenuItem("Lab 10/Додати звук")]
    public static void Setup()
    {
        // ---- імпорт: Load Type залежно від довжини звуку
        Import("cafe_ambience.wav",  AudioClipLoadType.Streaming,           0.7f); // 20 с - стрімінг з диска
        Import("radio_music.wav",    AudioClipLoadType.CompressedInMemory,  0.8f); // 8 с
        Import("coffee_machine.wav", AudioClipLoadType.CompressedInMemory,  0.8f); // 3 с
        Import("switch_click.wav",   AudioClipLoadType.DecompressOnLoad,    0.9f); // 0.4 с - миттєвий старт

        var scene = EditorSceneManager.OpenScene(ScenePath);

        // ---- Audio Listener: тільки один, на камері (голова гравця)
        Camera cam = Camera.main;
        foreach (var l in Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (l.gameObject != cam.gameObject) Object.DestroyImmediate(l);
        if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();

        var old = GameObject.Find("Audio");
        if (old != null) Object.DestroyImmediate(old);
        Transform audioRoot = new GameObject("Audio").transform;

        // ---- амбієнт: 2D, звучить однаково всюди
        var amb = new GameObject("Cafe_Ambience").AddComponent<AudioSource>();
        amb.transform.SetParent(audioRoot);
        amb.clip = Clip("cafe_ambience.wav");
        amb.loop = true;
        amb.playOnAwake = true;
        amb.volume = 0.12f;
        amb.spatialBlend = 0f;

        // ---- кавомашина на прилавку
        var metal = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Metal.mat");
        var machine = Box("Coffee_Machine", audioRoot, new Vector3(-3.4f, 1.24f, -2.0f), new Vector3(0.3f, 0.4f, 0.3f), metal);
        Point(machine, Clip("coffee_machine.wav"), 0.25f, 1.5f, 12f);

        // ---- радіо на правій стіні біля вікна
        var wood = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Wood.mat");
        var radio = Box("Radio", audioRoot, new Vector3(3.9f, 1.6f, 2.6f), new Vector3(0.15f, 0.22f, 0.4f), wood);
        Point(radio, Clip("radio_music.wav"), 0.1f, 2f, 15f);

        // ---- клік вимикача на об'єктах з ЛР7
        foreach (var target in Object.FindObjectsByType<RayActivatable>(FindObjectsSortMode.None))
        {
            var src = target.GetComponent<AudioSource>();
            if (src == null) src = target.gameObject.AddComponent<AudioSource>();
            src.clip = Clip("switch_click.wav");
            src.playOnAwake = false;
            src.loop = false;
            src.spatialBlend = 1f;
            src.rolloffMode = AudioRolloffMode.Logarithmic;
            src.minDistance = 1f;
            src.maxDistance = 10f;
            target.clickSound = src;
            EditorUtility.SetDirty(target);
        }

        // ---- реверберація приміщення
        var reverb = new GameObject("Cafe_Reverb").AddComponent<AudioReverbZone>();
        reverb.transform.SetParent(audioRoot);
        reverb.transform.position = new Vector3(0, 1.5f, 0);
        reverb.reverbPreset = AudioReverbPreset.Room;
        reverb.minDistance = 4f;
        reverb.maxDistance = 7f;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Lab 10: звук додано");
    }

    static void Point(GameObject go, AudioClip clip, float volume, float min, float max)
    {
        var src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.loop = true;
        src.playOnAwake = true;
        src.volume = volume;
        src.spatialBlend = 1f;                              // повністю 3D
        src.rolloffMode = AudioRolloffMode.Logarithmic;     // природне затухання
        src.minDistance = min;
        src.maxDistance = max;
        src.dopplerLevel = 0f;                              // джерела нерухомі
        src.spread = 0f;
        src.reverbZoneMix = 1f;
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

    static AudioClip Clip(string file) => AssetDatabase.LoadAssetAtPath<AudioClip>(AudioDir + file);

    static void Import(string file, AudioClipLoadType loadType, float quality)
    {
        var imp = (AudioImporter)AssetImporter.GetAtPath(AudioDir + file);
        imp.forceToMono = true;
        var s = imp.defaultSampleSettings;
        s.loadType = loadType;
        s.compressionFormat = AudioCompressionFormat.Vorbis;
        s.quality = quality;
        imp.defaultSampleSettings = s;
        imp.SaveAndReimport();
    }
}
