using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Casters;
using UnityEngine.XR.Interaction.Toolkit.UI;

/// <summary>
/// ЛР11: World Space UI.
///  - EventSystem з XR UI Input Module;
///  - головне меню (Почати / Інфо / Вихід) на 2 м перед гравцем;
///  - кнопка на стіні + інформаційна панель з меню страв;
///  - Color Tint і звук натискання на всіх кнопках;
///  - промінь контролера: дальність 10 м, UI Interaction увімкнено.
/// </summary>
public static class Lab11Setup
{
    const string ScenePath = "Assets/Scenes/VRCafe.unity";
    static Font font;

    [MenuItem("Lab 11/Додати меню та UI")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var click = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/switch_click.wav");

        foreach (var n in new[] { "UI", "EventSystem" })
        {
            var o = GameObject.Find(n);
            if (o != null) Object.DestroyImmediate(o);
        }

        // ---- EventSystem: XR UI Input Module замість Standalone Input Module
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<XRUIInputModule>();

        Transform uiRoot = new GameObject("UI").transform;

        // ---- головне меню: точка відліку - місце старту гравця
        Transform anchor = new GameObject("Menu Anchor (Player Start)").transform;
        anchor.SetParent(uiRoot);
        anchor.position = new Vector3(0, 0, -2.3f);

        Canvas menu = MakeCanvas("Main Menu Canvas", anchor, new Vector3(0, 1.5f, 2f), Quaternion.identity, 800, 600, click);
        var menuUi = menu.gameObject.AddComponent<MainMenu>();
        var sound = menu.GetComponent<UIClickSound>();

        Image bg = Panel("Background", menu.transform, 800, 600, new Color(0.1f, 0.1f, 0.15f, 0.95f));
        Label("Title", bg.transform, "Віртуальне кафе «Піцерія»", 56, FontStyle.Bold, new Vector2(0, 210), new Vector2(760, 90));

        // кнопки меню
        Transform buttons = new GameObject("Menu Buttons", typeof(RectTransform)).transform;
        buttons.SetParent(bg.transform, false);
        Button start = MakeButton("Button_Start", buttons, "Почати", new Vector2(0, 100), sound);
        Button info = MakeButton("Button_Info", buttons, "Інфо", new Vector2(0, 5), sound);
        Button soundBtn = MakeButton("Button_Sound", buttons, "Звук: увімк", new Vector2(0, -90), sound);
        Button exit = MakeButton("Button_Exit", buttons, "Вихід", new Vector2(0, -185), sound);
        var soundToggle = menu.gameObject.AddComponent<SoundToggle>();
        soundToggle.audioRoot = GameObject.Find("Audio");
        soundToggle.label = soundBtn.GetComponentInChildren<Text>();
        UnityEventTools.AddVoidPersistentListener(soundBtn.onClick, new UnityAction(soundToggle.Toggle));
        UnityEventTools.AddVoidPersistentListener(start.onClick, new UnityAction(menuUi.StartTour));
        UnityEventTools.AddVoidPersistentListener(info.onClick, new UnityAction(menuUi.ShowInfo));
        UnityEventTools.AddVoidPersistentListener(exit.onClick, new UnityAction(menuUi.Quit));

        // інформація про проєкт
        Transform projInfo = new GameObject("Project Info", typeof(RectTransform)).transform;
        projInfo.SetParent(bg.transform, false);
        Label("Info Text", projInfo,
            "VR-проєкт з дисципліни AR/VR.\nВіртуальне кафе з 3D-моделями їжі:\n" +
            "страви можна брати руками, лампи вмикати променем,\nпереміщатись телепортом і джойстиком.",
            34, FontStyle.Normal, new Vector2(0, 30), new Vector2(740, 260));
        Button back = MakeButton("Button_Back", projInfo, "Назад", new Vector2(0, -190), sound);
        UnityEventTools.AddVoidPersistentListener(back.onClick, new UnityAction(menuUi.HideInfo));

        menuUi.menuPanel = buttons.gameObject;
        menuUi.projectInfoPanel = projInfo.gameObject;
        var loco = GameObject.Find("XR Origin (XR Rig)").transform.Find("Locomotion");
        menuUi.locomotion = loco != null ? loco.gameObject : null;

        // ---- кнопка на лівій стіні + інформаційна панель
        Quaternion faceRoom = Quaternion.Euler(0, -90, 0);   // лицем до кімнати (стіна x = -4)
        Canvas wallBtnCanvas = MakeCanvas("Wall Info Button Canvas", uiRoot, new Vector3(-3.98f, 1.4f, 1.0f), faceRoom, 300, 120, click);
        Button wallBtn = MakeButton("Button_WallInfo", wallBtnCanvas.transform, "i  Меню кафе", Vector2.zero, wallBtnCanvas.GetComponent<UIClickSound>());
        ((RectTransform)wallBtn.transform).sizeDelta = new Vector2(300, 120);

        Canvas panelCanvas = MakeCanvas("Info Panel Canvas", uiRoot, new Vector3(-3.97f, 1.5f, 2.3f), faceRoom, 700, 560, click);
        var infoUi = panelCanvas.gameObject.AddComponent<InfoPanel>();
        Image panel = Panel("Info Panel", panelCanvas.transform, 700, 560, new Color(0.1f, 0.1f, 0.15f, 0.95f));
        Label("Title", panel.transform, "Меню кафе", 54, FontStyle.Bold, new Vector2(0, 220), new Vector2(660, 80));
        Label("Body", panel.transform,
            "Піца «Маргарита» — 180 грн\nБургер класичний — 140 грн\nХот-дог — 90 грн\n" +
            "Тако — 120 грн\nПончик шоколадний — 45 грн\nКава — 50 грн\n\nПрацюємо щодня 9:00–22:00",
            36, FontStyle.Normal, new Vector2(0, -10), new Vector2(640, 380));
        Button close = MakeButton("Button_Close", panel.transform, "X", new Vector2(300, 230), panelCanvas.GetComponent<UIClickSound>());
        ((RectTransform)close.transform).sizeDelta = new Vector2(70, 70);
        infoUi.panel = panel.gameObject;
        UnityEventTools.AddVoidPersistentListener(wallBtn.onClick, new UnityAction(infoUi.Toggle));
        UnityEventTools.AddVoidPersistentListener(close.onClick, new UnityAction(infoUi.Close));

        // ---- промінь контролерів: 10 м, UI увімкнено
        foreach (var nf in Object.FindObjectsByType<NearFarInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            nf.enableUIInteraction = true;
            var caster = nf.GetComponentInChildren<CurveInteractionCaster>(true);
            if (caster != null) { caster.castDistance = 10f; EditorUtility.SetDirty(caster); }
            EditorUtility.SetDirty(nf);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Lab 11: меню та UI додано");
    }

    static Canvas MakeCanvas(string name, Transform parent, Vector3 localPos, Quaternion rot, float w, float h, AudioClip click)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10;
        go.AddComponent<TrackedDeviceGraphicRaycaster>();
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = new Vector2(w, h);            // 800 x 600 "пікселів"
        rt.localScale = Vector3.one * 0.001f;         // 1 піксель = 1 мм -> 80 x 60 см
        rt.localPosition = localPos;
        rt.localRotation = rot;

        var src = go.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.spatialBlend = 1f;
        var snd = go.AddComponent<UIClickSound>();
        snd.clickClip = click;
        return canvas;
    }

    static Image Panel(string name, Transform parent, float w, float h, Color c)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        ((RectTransform)go.transform).sizeDelta = new Vector2(w, h);
        var img = go.AddComponent<Image>();
        img.color = c;
        return img;
    }

    static Text Label(string name, Transform parent, string text, int size, FontStyle style, Vector2 pos, Vector2 box)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = box;
        var t = go.AddComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.fontStyle = style;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.raycastTarget = false;
        return t;
    }

    static Button MakeButton(string name, Transform parent, string text, Vector2 pos, UIClickSound sound)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(360, 80);
        var img = go.AddComponent<Image>();
        img.color = Color.white;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.ColorTint;
        var cb = btn.colors;
        cb.normalColor = new Color(0.25f, 0.32f, 0.5f);       // спокійний синій
        cb.highlightedColor = new Color(0.35f, 0.55f, 0.9f);  // промінь навели - світлішає
        cb.pressedColor = new Color(0.2f, 0.75f, 0.4f);       // натиснули - зелений
        cb.selectedColor = cb.normalColor;
        cb.fadeDuration = 0.1f;
        btn.colors = cb;
        Label("Text", go.transform, text, 42, FontStyle.Bold, Vector2.zero, rt.sizeDelta);
        if (sound != null)
            UnityEventTools.AddVoidPersistentListener(btn.onClick, new UnityAction(sound.PlayClick));
        return btn;
    }
}
