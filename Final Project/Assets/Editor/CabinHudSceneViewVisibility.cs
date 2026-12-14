using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Keep the runtime overlay visible in Game view while decluttering Scene view.
[InitializeOnLoad]
public static class CabinHudSceneViewVisibility
{
    private const string ScenePath = "Assets/Scenes/Cabin_Main.unity";
    private const string HudName = "Cabin HUD";

    static CabinHudSceneViewVisibility()
    {
        EditorApplication.delayCall += HideHudInSceneView;
        EditorSceneManager.sceneOpened += (scene, _) =>
        {
            if (scene.path == ScenePath)
                EditorApplication.delayCall += HideHudInSceneView;
        };
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredEditMode)
                EditorApplication.delayCall += HideHudInSceneView;
        };
    }

    [MenuItem("Cabin/World Polish/Hide Main HUD in Scene View")]
    public static void HideHudInSceneView()
    {
        if (SceneManager.GetActiveScene().path != ScenePath)
            return;

        GameObject hud = GameObject.Find(HudName);
        if (hud != null)
            SceneVisibilityManager.instance.Hide(hud, true);
    }

    [MenuItem("Cabin/World Polish/Show Main HUD in Scene View")]
    public static void ShowHudInSceneView()
    {
        if (SceneManager.GetActiveScene().path != ScenePath)
            return;

        GameObject hud = GameObject.Find(HudName);
        if (hud != null)
            SceneVisibilityManager.instance.Show(hud, true);
    }
}
