using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class StageStartup
{
    const string ScenePath = "Assets/Scenes/stage1_1.unity";
    static StageStartup()
    {
        if (!Application.isBatchMode)
            EditorApplication.delayCall += OpenIfUntitled;
    }

    static void OpenIfUntitled()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount != 1 ||
            SessionState.GetBool("StageStartup.Checked", false)) return;
        SessionState.SetBool("StageStartup.Checked", true);
        Scene active = SceneManager.GetActiveScene();
        if (active.IsValid() && active.isLoaded && !active.isDirty && string.IsNullOrEmpty(active.path)
            && active.rootCount <= 2 && AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        else return;
        Scene stage = SceneManager.GetSceneByPath(ScenePath);
        if (stage.IsValid() && stage.isLoaded)
        {
            SceneManager.SetActiveScene(stage);
            if (!active.isDirty) EditorSceneManager.CloseScene(active, true);
        }
    }
}
