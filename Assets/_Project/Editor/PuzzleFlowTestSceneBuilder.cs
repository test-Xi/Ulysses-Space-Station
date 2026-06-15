using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PuzzleFlowTestSceneBuilder
{
    private const string SceneFolder = "Assets/_Project/Scenes";
    private const string ScenePath = SceneFolder + "/PuzzleFlow_TestScene.unity";

    [MenuItem("Tools/Space Station/Create Puzzle Flow Test Scene")]
    public static void CreateTestScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog(
                "Puzzle Flow Test Scene",
                "PuzzleFlow_TestScene already exists. Replace it?",
                "Replace",
                "Cancel"))
        {
            return;
        }

        EnsureFolder("Assets", "_Project");
        EnsureFolder("Assets/_Project", "Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("GameFlow");

        GameObject gameManagerObject = new GameObject("GameManager");
        gameManagerObject.transform.SetParent(root.transform);
        GameManager gameManager = gameManagerObject.AddComponent<GameManager>();

        SerializedObject serializedGameManager = new SerializedObject(gameManager);
        serializedGameManager.FindProperty("startAutomatically").boolValue = true;
        serializedGameManager.ApplyModifiedPropertiesWithoutUndo();

        CreateManager<TimerManager>(root.transform, "TimerManager");
        CreateManager<ObjectiveManager>(root.transform, "ObjectiveManager");
        CreateManager<ResultManager>(root.transform, "ResultManager");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = root;
    }

    private static void CreateManager<T>(Transform parent, string objectName) where T : Component
    {
        GameObject managerObject = new GameObject(objectName);
        managerObject.transform.SetParent(parent);
        managerObject.AddComponent<T>();
    }

    private static void EnsureFolder(string parentFolder, string folderName)
    {
        string path = parentFolder + "/" + folderName;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parentFolder, folderName);
        }
    }
}
