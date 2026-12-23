using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Utilidades compartidas para construir pantallas de UI por codigo (menu, game over...).</summary>
public static class UIKit {
    public const string MenuScene = "MainMenu";
    public const string Tamagochi = "Tamagochi";

    public static readonly Color ButtonNormal = new Color(0.14f, 0.20f, 0.30f, 0.96f);
    public static readonly Color ButtonHover = new Color(0.26f, 0.45f, 0.62f, 1f);
    public static readonly Color ButtonPressed = new Color(0.09f, 0.14f, 0.21f, 1f);

    // ------------------------------------------------------------ acciones

    public static void LoadScene(string sceneName) {
        Time.timeScale = 1f; // por si veniamos de una pausa (game over)
        if (!Application.CanStreamedLevelBeLoaded(sceneName)) {
            Debug.LogError($"La escena '{sceneName}' no esta en File > Build Profiles > Scene List.");
            return;
        }
        SceneManager.LoadScene(sceneName);
    }

    public static void ReloadCurrentScene() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public static void Quit() {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // en el editor, para el Play
#else
        Application.Quit();
#endif
    }

    // ------------------------------------------------------------ construccion

    public static void EnsureEventSystem() {
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;
        var go = new GameObject("EventSystem", typeof(EventSystem));
        var module = go.AddComponent<InputSystemUIInputModule>();
        module.AssignDefaultActions();
    }

    public static Canvas NewCanvas(string name, Transform parent, int sortingOrder) {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    public static RectTransform NewRect(string name, Transform parent) {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    public static void Stretch(RectTransform rt) {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    public static Image NewPanel(string name, Transform parent, Color color) {
        RectTransform rt = NewRect(name, parent);
        Stretch(rt);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        return img;
    }

    /// <summary>Texto centrado en pantalla (anchor al centro) con posicion y tamaño de caja.</summary>
    public static Text NewText(string name, Transform parent, string content, int size, Color color,
                               Vector2 position, Vector2 box, bool bold = false, bool outline = true) {
        RectTransform rt = NewRect(name, parent);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = box;

        var t = rt.gameObject.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = content;
        t.fontSize = size;
        t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = color;
        t.supportRichText = true;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;

        if (outline) {
            var o = rt.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0f, 0f, 0f, 0.85f);
            o.effectDistance = new Vector2(3f, -3f);
        }
        return t;
    }

    public static Button NewButton(Transform parent, string label, Vector2 position, Vector2 size, UnityAction onClick) {
        RectTransform rt = NewRect("Btn_" + label, parent);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;

        var img = rt.gameObject.AddComponent<Image>();
        img.color = Color.white; // el color real lo pone el ColorBlock del boton

        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.ColorTint;
        var cb = btn.colors;
        cb.normalColor = ButtonNormal;
        cb.highlightedColor = ButtonHover;
        cb.pressedColor = ButtonPressed;
        cb.selectedColor = ButtonNormal; // evita que se quede "iluminado" tras pulsar
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0.06f;
        btn.colors = cb;
        var nav = btn.navigation;
        nav.mode = Navigation.Mode.None;
        btn.navigation = nav;
        btn.onClick.AddListener(onClick);

        var outline = rt.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(1f, 1f, 1f, 0.18f);
        outline.effectDistance = new Vector2(2f, -2f);

        NewText("Label", rt, label, 40, Color.white, Vector2.zero, size, true, false);
        return btn;
    }
}
