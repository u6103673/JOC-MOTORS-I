using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menu principal: Jugar, Configuracion (de momento vacia) y Salir.
/// Toda la interfaz se construye por codigo al empezar la escena.
/// </summary>
public class MainMenu : MonoBehaviour {
    [SerializeField, Tooltip("Escena que se carga al pulsar Jugar (debe estar en Build Profiles > Scene List)")]
    private string playScene = "TowerDefense";

    [SerializeField, Tooltip("Pares base+torreta de las torres que decoran el menu")]
    private Sprite[] showcase;

    private GameObject mainPanel;
    private GameObject settingsPanel;
    private readonly List<RectTransform> turrets = new List<RectTransform>();

    private void Awake() {
        Time.timeScale = 1f;
        UIKit.EnsureEventSystem();
        BuildUI();
        ShowSettings(false);
    }

    private void Update() {
        // las torretas del escaparate barren de un lado a otro
        for (int i = 0; i < turrets.Count; i++) {
            float a = Mathf.Sin(Time.unscaledTime * 1.3f + i * 1.1f) * 40f;
            turrets[i].localRotation = Quaternion.Euler(0f, 0f, a);
        }
    }

    private void Play() {
        UIKit.LoadScene(playScene);
    }

    private void ShowSettings(bool show) {
        settingsPanel.SetActive(show);
        mainPanel.SetActive(!show);
    }

    // ------------------------------------------------------------------ UI

    private void BuildUI() {
        Canvas canvas = UIKit.NewCanvas("MenuCanvas", transform, 10);
        Transform root = canvas.transform;

        BuildBackground(root);

        // ---------------- panel principal
        mainPanel = UIKit.NewRect("MainPanel", root).gameObject;
        UIKit.Stretch((RectTransform)mainPanel.transform);
        Transform p = mainPanel.transform;

        UIKit.NewText("Title", p, "ZAPTD", 140, Color.white, new Vector2(0f, 330f), new Vector2(1700f, 190f), true);
        UIKit.NewText("Subtitle", p, "Defiende tu base", 48, new Color(0.9f, 0.95f, 0.85f), new Vector2(0f, 235f), new Vector2(1000f, 70f));

        BuildShowcase(p, new Vector2(0f, 95f));

        var size = new Vector2(560f, 100f);
        UIKit.NewButton(p, "Jugar", new Vector2(0f, -70f), size, Play);
        UIKit.NewButton(p, "Configuración", new Vector2(0f, -190f), size, () => ShowSettings(true));
        UIKit.NewButton(p, "Salir", new Vector2(0f, -310f), size, UIKit.Quit);

        // ---------------- panel de configuracion (vacio por ahora)
        RectTransform sp = UIKit.NewRect("SettingsPanel", root);
        UIKit.Stretch(sp);
        settingsPanel = sp.gameObject;

        UIKit.NewPanel("Dim", sp, new Color(0f, 0f, 0f, 0.55f));

        var box = UIKit.NewRect("Box", sp);
        box.anchorMin = box.anchorMax = box.pivot = new Vector2(0.5f, 0.5f);
        box.sizeDelta = new Vector2(1000f, 640f);
        box.gameObject.AddComponent<Image>().color = new Color(0.08f, 0.11f, 0.16f, 0.96f);

        UIKit.NewText("Title", box, "Configuración", 80, Color.white, new Vector2(0f, 220f), new Vector2(900f, 110f), true);
        UIKit.NewText("Info", box, "Aquí irán las opciones del juego.\nPróximamente…", 42,
                      new Color(0.8f, 0.85f, 0.9f), new Vector2(0f, 30f), new Vector2(850f, 200f), false, false);
        UIKit.NewButton(box, "Volver", new Vector2(0f, -220f), new Vector2(420f, 90f), () => ShowSettings(false));
    }

    // Fondo de bloques de hierba (los mismos verdes que las casillas del juego).
    private void BuildBackground(Transform root) {
        const int w = 32, h = 18;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        for (int y = 0; y < h; y++) {
            for (int x = 0; x < w; x++) {
                tex.SetPixel(x, y, TowerSlot.GrassColor(new Vector2(x, y)));
            }
        }
        tex.Apply();

        RectTransform rt = UIKit.NewRect("Grass", root);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        var raw = rt.gameObject.AddComponent<RawImage>();
        raw.texture = tex;
        raw.raycastTarget = false;
        var fit = rt.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; // cubre la pantalla sin deformar los bloques
        fit.aspectRatio = w / (float)h;

        UIKit.NewPanel("Shade", root, new Color(0f, 0.04f, 0.02f, 0.45f));
    }

    private void BuildShowcase(Transform parent, Vector2 center) {
        if (showcase == null || showcase.Length < 2) return;

        int count = showcase.Length / 2;
        const float size = 150f, step = 190f;
        float startX = center.x - (count - 1) * step * 0.5f;

        for (int i = 0; i < count; i++) {
            Vector2 pos = new Vector2(startX + i * step, center.y);
            NewIcon("TowerBase", parent, showcase[i * 2], pos, size);
            turrets.Add(NewIcon("TowerTurret", parent, showcase[i * 2 + 1], pos, size));
        }
    }

    private static RectTransform NewIcon(string name, Transform parent, Sprite sprite, Vector2 pos, float size) {
        RectTransform rt = UIKit.NewRect(name, parent);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(size, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        return rt;
    }
}
