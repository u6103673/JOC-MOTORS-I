using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Crea la escena Assets/Scenes/MainMenu.unity (si no existe) y la deja la primera de la lista de escenas
/// del build, seguida de TowerDefense. Se ejecuta sola al abrir el proyecto.
/// Menu: Tamagochi > Menu principal > Reconstruir escena
/// </summary>
[InitializeOnLoad]
public static class MenuSceneBuilder {
    private const string ScenePath = "Assets/Scenes/MainMenu.unity";
    private const string GameScenePath = "Assets/Scenes/TowerDefense.unity";
    private const string SpritesDir = "Assets/Art/Sprites/Towers";

    static MenuSceneBuilder() {
        EditorApplication.delayCall += AutoBuild;
    }

    private static void AutoBuild() {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(ScenePath)) return;
        Build();
    }

    [MenuItem("Tamagochi/Menu principal/Reconstruir escena")]
    public static void Build() {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.1f, 0.07f);
        camGo.AddComponent<AudioListener>();
        SceneManager.MoveGameObjectToScene(camGo, scene);

        var menuGo = new GameObject("MainMenu");
        var menu = menuGo.AddComponent<MainMenu>();
        SceneManager.MoveGameObjectToScene(menuGo, scene);

        // sprites de decoracion: base + torreta de cada torre
        var sprites = new List<Sprite>();
        foreach (string n in new[] { "mg", "flame", "laser", "cannon" }) {
            var b = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/{n}_base.png");
            var t = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/{n}_turret.png");
            if (b != null && t != null) { sprites.Add(b); sprites.Add(t); }
        }
        var so = new SerializedObject(menu);
        SerializedProperty prop = so.FindProperty("showcase");
        prop.arraySize = sprites.Count;
        for (int i = 0; i < sprites.Count; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorSceneManager.CloseScene(scene, true);

        SetupBuildSettings();
        AssetDatabase.Refresh();
        Debug.Log("[Menu] Escena creada en " + ScenePath + " y añadida al build.");
    }

    private static void SetupBuildSettings() {
        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        list.RemoveAll(s => s.path == ScenePath);
        list.Insert(0, new EditorBuildSettingsScene(ScenePath, true)); // el menu es la primera escena

        if (File.Exists(GameScenePath) && !list.Exists(s => s.path == GameScenePath)) {
            list.Add(new EditorBuildSettingsScene(GameScenePath, true));
        }
        EditorBuildSettings.scenes = list.ToArray();
    }
}
