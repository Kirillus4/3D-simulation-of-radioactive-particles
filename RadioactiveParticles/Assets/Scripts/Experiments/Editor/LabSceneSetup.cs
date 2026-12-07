using System.Collections.Generic;
using UnityEditor;

public static class LabSceneSetup
{
    [InitializeOnLoadMethod]
    private static void OnImport()
    {
        EditorApplication.delayCall += AddScenes;
    }

    [MenuItem("Tools/Лаборатория/Добавить сцены в сборку")]
    private static void AddScenes()
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool changed = false;

        foreach (string path in LabExperiments.ScenePaths)
        {
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(path))
                return;

            int index = scenes.FindIndex(scene => scene.path == path);
            if (index < 0)
                scenes.Add(new EditorBuildSettingsScene(path, true));
            else if (!scenes[index].enabled)
                scenes[index] = new EditorBuildSettingsScene(path, true);
            else
                continue;

            changed = true;
        }

        if (changed)
            EditorBuildSettings.scenes = scenes.ToArray();
    }
}
