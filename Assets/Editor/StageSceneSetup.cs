using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class StageSceneSetup
{
    private const string FirstStage = "Assets/Scenes/SampleScene.unity";
    private const string SecondStage = "Assets/Scenes/Stage2.unity";
    private const string BossStage = "Assets/Scenes/BossStage.unity";

    [MenuItem("Tools/Stages/Create Stage 2 and Boss Stage")]
    public static void CreateStages()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Stop Play mode before creating stages.");
            return;
        }

        if (EditorSceneManager.GetActiveScene().path != FirstStage)
        {
            Debug.LogError("Open SampleScene before creating the new stages.");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SecondStage) != null ||
            AssetDatabase.LoadAssetAtPath<SceneAsset>(BossStage) != null)
        {
            Debug.LogError("Stage2 or BossStage already exists. Existing scenes were not overwritten.");
            return;
        }

        EditorSceneManager.SaveOpenScenes();
        if (!AssetDatabase.CopyAsset(FirstStage, SecondStage) ||
            !AssetDatabase.CopyAsset(FirstStage, BossStage))
        {
            Debug.LogError("Could not copy the original scene. Check the Scenes folder.");
            return;
        }

        ConfigureFirstStage();
        ConfigureSecondStage();
        ConfigureBossStage();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(FirstStage, true),
            new EditorBuildSettingsScene(SecondStage, true),
            new EditorBuildSettingsScene(BossStage, true)
        };
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(FirstStage);
        Debug.Log("Created Stage2 and BossStage, then registered the three stages in Build Profiles.");
    }

    [MenuItem("Tools/Stages/Test Advance To Next Stage")]
    public static void TestAdvance()
    {
        if (!EditorApplication.isPlaying) return;
        GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
        if (flow != null) flow.CompleteLevel();
    }
    private static void ConfigureFirstStage()
    {
        SetNextStage("Stage2");
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
    }

    private static void ConfigureSecondStage()
    {
        EditorSceneManager.OpenScene(SecondStage);
        SetNextStage("BossStage");

        // The second stage is a safe copy of the first, ready for its own layout edits.
        GameObject background = GameObject.Find("Backgrounds_0");
        if (background != null)
        {
            SpriteRenderer renderer = background.GetComponent<SpriteRenderer>();
            if (renderer != null) renderer.color = new Color(0.78f, 0.88f, 1f, 1f);
        }

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
    }

    private static void ConfigureBossStage()
    {
        EditorSceneManager.OpenScene(BossStage);
        SetNextStage(string.Empty);
        Scene scene = EditorSceneManager.GetActiveScene();

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (!KeepInBossArena(root.name)) UnityEngine.Object.DestroyImmediate(root);
        }

        GameObject floor = GameObject.Find("Tiles_20");
        GameObject player = GameObject.Find("Player");
        GameObject castle = GameObject.Find("Level-end_5");
        if (floor == null || player == null || castle == null)
            throw new InvalidOperationException("Boss arena needs the original floor, player, and castle.");

        floor.name = "BossArenaFloor";
        floor.transform.position = new Vector3(0f, -4.65f, 0f);
        SpriteRenderer floorSprite = floor.GetComponent<SpriteRenderer>();
        BoxCollider2D floorCollider = floor.GetComponent<BoxCollider2D>();
        floorSprite.size = new Vector2(20f, 0.59f);
        floorCollider.size = floorSprite.size;
        floorCollider.offset = Vector2.zero;

        player.transform.position = new Vector3(-7f, -3.7f, 0f);
        castle.transform.position = new Vector3(7f, -3.1f, 0f);
        // The boss defeat script will call GameFlowManager.CompleteLevel later.
        LevelGoal goal = castle.GetComponent<LevelGoal>();
        if (goal != null) goal.enabled = false;
        Collider2D goalCollider = castle.GetComponent<Collider2D>();
        if (goalCollider != null) goalCollider.enabled = false;

        GameObject bossSpawn = new GameObject("BossSpawn");
        bossSpawn.transform.position = new Vector3(3f, -3.7f, 0f);

        EditorSceneManager.SaveScene(scene);
    }

    private static bool KeepInBossArena(string name)
    {
        return name == "Main Camera" || name == "Global Light 2D" ||
               name == "Player" || name == "Backgrounds_0" ||
               name == "Canvas" || name == "EventSystem" ||
               name == "GameManager" || name == "Tiles_20" ||
               name == "Level-end_5";
    }

    private static void SetNextStage(string sceneName)
    {
        GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
        if (flow == null) throw new InvalidOperationException("GameFlowManager was not found.");
        SerializedObject serialized = new SerializedObject(flow);
        serialized.FindProperty("nextSceneName").stringValue = sceneName;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}

