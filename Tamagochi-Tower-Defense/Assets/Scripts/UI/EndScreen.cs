using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pantalla de fin de partida (game over o victoria) con tres botones:
/// Reintentar, Menu principal y Salir. Se construye sola por codigo.
/// </summary>
public static class EndScreen {
    private static GameObject current;

    public static void Show(bool victory) {
        if (current != null) return;

        UIKit.EnsureEventSystem();

        Canvas canvas = UIKit.NewCanvas("EndScreen", null, 200);
        current = canvas.gameObject;
        Transform root = canvas.transform;

        UIKit.NewPanel("Overlay", root, new Color(0.02f, 0.03f, 0.05f, 0.82f));

        string title = victory ? "¡NIVEL SUPERADO!" : "GAME OVER";
        Color titleColor = victory ? new Color(0.35f, 1f, 0.45f) : new Color(1f, 0.28f, 0.28f);
        string sub = victory ? "Has defendido la base" : "Los enemigos han destruido tu base";

        UIKit.NewText("Title", root, title, 130, titleColor, new Vector2(0f, 250f), new Vector2(1500f, 170f), true);
        UIKit.NewText("Subtitle", root, sub, 42, new Color(0.85f, 0.88f, 0.92f), new Vector2(0f, 150f), new Vector2(1200f, 60f));

        var size = new Vector2(560f, 100f);
        UIKit.NewButton(root, "Reintentar", new Vector2(0f, 20f), size, UIKit.ReloadCurrentScene);
        UIKit.NewButton(root, "Pasar al siguiente dia", new Vector2(0f, -100f), size, () => UIKit.LoadScene(UIKit.Tamagochi));
        UIKit.NewButton(root, "Salir del juego", new Vector2(0f, -220f), size, UIKit.Quit);
    }
}
