using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Tienda y construccion: dibuja la barra de torres abajo, y deja colocar la torre elegida
/// en las casillas libres (TowerSlot) pagando su precio.
///   - Clic en un boton de la tienda (o teclas 1-4) para elegir torre
///   - Clic izquierdo sobre una casilla libre para construir
///   - Clic derecho o Escape para cancelar
/// </summary>
[RequireComponent(typeof(Economy))]
public class BuildManager : MonoBehaviour {
    [SerializeField, Tooltip("Prefabs de las torres. Se rellenan solos al añadir el componente.")]
    private Tower[] towers;

    private Economy economy;
    private Camera cam;

    private int selected = -1;
    private TowerSlot hovered;

    private class ShopButton {
        public Tower tower;
        public Image background;
        public Outline outline;
        public Image[] icons;
        public Text price;
    }
    private readonly List<ShopButton> buttons = new List<ShopButton>();

    // vista previa (fantasma) y anillo de alcance
    private GameObject ghost;
    private SpriteRenderer ghostBase;
    private SpriteRenderer ghostTurret;
    private LineRenderer rangeRing;

    private static readonly Color Gold = new Color(1f, 0.88f, 0.25f);

#if UNITY_EDITOR
    // Al añadir el componente en el editor, busca solo los prefabs de torres.
    private void Reset() {
        var found = new List<Tower>();
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Art/Prefabs/Towers" })) {
            var go = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
            if (go != null && go.TryGetComponent(out Tower t)) found.Add(t);
        }
        found.Sort((a, b) => a.Price.CompareTo(b.Price));
        towers = found.ToArray();
    }
#endif

    private void Awake() {
        economy = GetComponent<Economy>();
        if (towers == null || towers.Length == 0) {
            Debug.LogWarning("BuildManager: no hay torres en la lista 'Towers'. Arrastra los prefabs de Assets/Art/Prefabs/Towers.", this);
            towers = new Tower[0];
        }
        cam = Camera.main != null ? Camera.main : FindFirstObjectByType<Camera>();
        EnsureEventSystem();
        BuildShopUI();
        BuildGhost();
    }

    // ------------------------------------------------------------------ bucle

    private void Update() {
        Mouse mouse = Mouse.current;
        Keyboard kb = Keyboard.current;
        if (mouse == null) return;

        bool gameOver = BaseHealth.main != null && BaseHealth.main.IsGameOver;
        if (gameOver) {
            Deselect();
            RefreshShop();
            return;
        }

        // teclas 1..9 eligen torre
        if (kb != null) {
            for (int i = 0; i < towers.Length && i < 9; i++) {
                if (kb[Key.Digit1 + i].wasPressedThisFrame) Select(i);
            }
            if (kb.escapeKey.wasPressedThisFrame) Deselect();
        }
        if (mouse.rightButton.wasPressedThisFrame) Deselect();

        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        TowerSlot slot = overUI ? null : SlotUnderPointer(mouse.position.ReadValue());

        UpdateHover(slot);

        if (selected >= 0 && slot != null && mouse.leftButton.wasPressedThisFrame) {
            TryBuild(slot);
        }

        RefreshShop();
    }

    // ------------------------------------------------------------ construccion

    private void Select(int index) {
        selected = (selected == index) ? -1 : index; // pulsar otra vez la misma, la deselecciona
    }

    private void Deselect() {
        selected = -1;
        UpdateHover(null);
    }

    private TowerSlot SlotUnderPointer(Vector2 screenPos) {
        if (cam == null) return null;
        Vector2 world = cam.ScreenToWorldPoint(screenPos);
        foreach (Collider2D c in Physics2D.OverlapPointAll(world)) {
            if (c.TryGetComponent(out TowerSlot s)) return s;
        }
        return null;
    }

    private void UpdateHover(TowerSlot slot) {
        if (hovered != null && hovered != slot) hovered.SetHighlight(TowerSlot.Highlight.None);
        hovered = slot;

        if (selected < 0 || slot == null) {
            if (hovered != null) hovered.SetHighlight(TowerSlot.Highlight.None);
            ghost.SetActive(false);
            return;
        }

        Tower t = towers[selected];
        bool ok = slot.IsFree && economy.CanAfford(t.Price);
        slot.SetHighlight(ok ? TowerSlot.Highlight.Valid : TowerSlot.Highlight.Invalid);
        ShowGhost(t, slot.transform.position, ok);
    }

    private void TryBuild(TowerSlot slot) {
        Tower prefab = towers[selected];

        if (!slot.IsFree) return;
        if (!economy.TrySpend(prefab.Price)) {
            economy.FlashNotEnough();
            return;
        }

        Vector3 pos = slot.transform.position;
        pos.z = 0f;
        Tower built = Instantiate(prefab, pos, Quaternion.identity);
        slot.Occupy(built);

        // si ya no llega para otra igual, se suelta la seleccion
        if (!economy.CanAfford(prefab.Price)) Deselect();
        else UpdateHover(slot);
    }

    // ------------------------------------------------------------ vista previa

    private void BuildGhost() {
        ghost = new GameObject("TowerGhost");
        ghost.transform.SetParent(transform, false);

        ghostBase = NewGhostSprite("Base", 30);
        ghostTurret = NewGhostSprite("Turret", 31);

        var ring = new GameObject("RangeRing");
        ring.transform.SetParent(ghost.transform, false);
        rangeRing = ring.AddComponent<LineRenderer>();
        rangeRing.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        rangeRing.useWorldSpace = false;
        rangeRing.loop = true;
        rangeRing.widthMultiplier = 0.05f;
        rangeRing.sortingOrder = 29;
        rangeRing.positionCount = 64;

        ghost.SetActive(false);
    }

    private SpriteRenderer NewGhostSprite(string name, int order) {
        var go = new GameObject(name);
        go.transform.SetParent(ghost.transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = order;
        return sr;
    }

    private void ShowGhost(Tower t, Vector3 pos, bool ok) {
        pos.z = 0f;
        ghost.transform.position = pos;

        var (baseSprite, turretSprite) = IconSprites(t);
        Color tint = ok ? new Color(1f, 1f, 1f, 0.65f) : new Color(1f, 0.4f, 0.4f, 0.65f);
        ghostBase.sprite = baseSprite;
        ghostTurret.sprite = turretSprite;
        ghostBase.color = ghostTurret.color = tint;

        float r = t.Range;
        for (int i = 0; i < rangeRing.positionCount; i++) {
            float a = i / (float)rangeRing.positionCount * Mathf.PI * 2f;
            rangeRing.SetPosition(i, new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f));
        }
        Color rc = ok ? new Color(1f, 1f, 1f, 0.6f) : new Color(1f, 0.3f, 0.3f, 0.6f);
        rangeRing.startColor = rangeRing.endColor = rc;

        ghost.SetActive(true);
    }

    private static (Sprite, Sprite) IconSprites(Tower t) {
        Sprite b = t.GetComponent<SpriteRenderer>()?.sprite;
        Transform turret = t.transform.Find("Turret");
        Sprite tu = turret != null ? turret.GetComponent<SpriteRenderer>()?.sprite : null;
        return (b, tu);
    }

    // -------------------------------------------------------------------- UI

    private static void EnsureEventSystem() {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        var go = new GameObject("EventSystem", typeof(EventSystem));
        var module = go.AddComponent<InputSystemUIInputModule>();
        module.AssignDefaultActions();
    }

    private void BuildShopUI() {
        var canvasGo = new GameObject("ShopUI");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGo.AddComponent<GraphicRaycaster>();

        const float w = 190f, h = 210f, gap = 14f;
        float total = towers.Length * w + (towers.Length + 1) * gap;

        RectTransform panel = NewRect("Panel", canvasGo.transform);
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0f);
        panel.anchoredPosition = new Vector2(0f, 18f);
        panel.sizeDelta = new Vector2(total, h + gap * 2f);
        panel.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);

        for (int i = 0; i < towers.Length; i++) {
            int index = i;
            Tower t = towers[i];
            var sb = new ShopButton { tower = t };

            RectTransform rt = NewRect("Btn_" + t.displayName, panel);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(gap + i * (w + gap), 0f);

            sb.background = rt.gameObject.AddComponent<Image>();
            var btn = rt.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => Select(index));
            sb.outline = rt.gameObject.AddComponent<Outline>();
            sb.outline.effectColor = Gold;
            sb.outline.effectDistance = new Vector2(5f, -5f);
            sb.outline.enabled = false;

            // icono = base + torreta
            var (baseSprite, turretSprite) = IconSprites(t);
            var iconBase = NewImage("IconBase", rt, baseSprite, new Vector2(0f, 28f), 120f);
            var iconTurret = NewImage("IconTurret", rt, turretSprite, new Vector2(0f, 28f), 120f);
            sb.icons = new[] { iconBase, iconTurret };

            Text name = NewText("Name", rt, 24, TextAnchor.MiddleCenter, new Vector2(0f, -56f), new Vector2(w, 34f));
            name.text = "<b>[" + (i + 1) + "]</b> " + t.displayName;
            sb.price = NewText("Price", rt, 34, TextAnchor.MiddleCenter, new Vector2(0f, -88f), new Vector2(w, 44f));
            sb.price.fontStyle = FontStyle.Bold;
            sb.price.text = Economy.Symbol + " " + t.Price;

            buttons.Add(sb);
        }
    }

    private void RefreshShop() {
        for (int i = 0; i < buttons.Count; i++) {
            ShopButton b = buttons[i];
            bool afford = economy.CanAfford(b.tower.Price);
            bool sel = i == selected;

            b.background.color = sel ? new Color(0.22f, 0.42f, 0.2f, 0.95f) : new Color(0.12f, 0.14f, 0.18f, 0.92f);
            b.outline.enabled = sel;
            b.price.color = afford ? Gold : new Color(1f, 0.35f, 0.35f);

            Color ic = afford ? Color.white : new Color(1f, 1f, 1f, 0.4f);
            foreach (Image img in b.icons) img.color = ic;
        }
    }

    private static RectTransform NewRect(string name, Transform parent) {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    private static Image NewImage(string name, Transform parent, Sprite sprite, Vector2 pos, float size) {
        RectTransform rt = NewRect(name, parent);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(size, size);
        rt.anchoredPosition = pos;
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        return img;
    }

    private static Text NewText(string name, Transform parent, int size, TextAnchor anchor, Vector2 pos, Vector2 box) {
        RectTransform rt = NewRect(name, parent);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = box;
        rt.anchoredPosition = pos;
        var t = rt.gameObject.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = size;
        t.alignment = anchor;
        t.color = Color.white;
        t.supportRichText = true;
        t.raycastTarget = false;
        return t;
    }
}
