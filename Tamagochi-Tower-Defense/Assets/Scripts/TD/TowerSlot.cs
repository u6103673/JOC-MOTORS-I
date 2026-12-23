using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Casilla donde se puede construir una torre (las "Cela" del mapa).
/// Se añade sola a todas las casillas al empezar la escena, y les da su color de hierba.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class TowerSlot : MonoBehaviour {
    public enum Highlight { None, Valid, Invalid }

    public Tower Occupant { get; private set; }
    public bool IsFree => Occupant == null; // Unity: una torre destruida cuenta como null

    private SpriteRenderer sr;
    private Color baseColor;

    // Cualquier objeto cuyo nombre empiece por "Cela" que tenga BoxCollider2D es una casilla.
    // Se prepara en la primera escena y en CADA escena que se cargue despues (por ejemplo,
    // al venir desde el menu principal).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init() {
        SceneManager.sceneLoaded -= OnSceneLoaded; // evita duplicar la suscripcion
        SceneManager.sceneLoaded += OnSceneLoaded;
        SetupSlots();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
        SetupSlots();
    }

    private static void SetupSlots() {
        var colliders = FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None);
        foreach (var c in colliders) {
            if (c.name.StartsWith("Cela") && c.GetComponent<SpriteRenderer>() != null
                && !c.TryGetComponent<TowerSlot>(out _)) {
                c.gameObject.AddComponent<TowerSlot>();
            }
        }
    }

    private void Awake() {
        sr = GetComponent<SpriteRenderer>();
        baseColor = GrassColor(transform.position);
        sr.color = baseColor;
    }

    public void Occupy(Tower tower) {
        Occupant = tower;
    }

    public void SetHighlight(Highlight h) {
        switch (h) {
            case Highlight.Valid:
                sr.color = Color.Lerp(baseColor, Color.white, 0.45f);
                break;
            case Highlight.Invalid:
                sr.color = Color.Lerp(baseColor, new Color(1f, 0.2f, 0.2f), 0.55f);
                break;
            default:
                sr.color = baseColor;
                break;
        }
    }

    // ------------------------------------------------------------ color de hierba

    /// <summary>Verde de hierba que varia un poco de una casilla a otra (siempre el mismo para la misma posicion).</summary>
    public static Color GrassColor(Vector2 position) {
        float r = Hash01(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y));
        float g = Hash01(Mathf.RoundToInt(position.y) + 101, Mathf.RoundToInt(position.x) - 57);

        float hue = Mathf.Lerp(0.28f, 0.315f, g);
        float sat = Mathf.Lerp(0.64f, 0.54f, r);
        float val = Mathf.Lerp(0.55f, 0.69f, r);
        return Color.HSVToRGB(hue, sat, val);
    }

    private static float Hash01(int x, int y) {
        unchecked {
            uint h = (uint)(x * 374761393 + y * 668265263);
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777215f;
        }
    }
}