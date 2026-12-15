using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MovingPlatformSetup
{
    [MenuItem("Tools/Platforms/Configure Two Moving Platforms")]
    public static void Configure()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Stop Play mode before configuring moving platforms.");
            return;
        }

        ConfigureOne("Tiles_20 (10)", new Vector2(46.85f, 4.39f), 1.25f, 1.1f);
        ConfigureOne("Grounds_23 (10)", new Vector2(57.37f, 4.22f), 1.15f, 1.1f);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Configured the two circled platforms for horizontal movement.");
    }

    private static void ConfigureOne(string objectName, Vector2 expectedPosition, float range, float speed)
    {
        GameObject platform = GameObject.Find(objectName);
        if (platform == null || Vector2.Distance(platform.transform.position, expectedPosition) > 0.2f)
        {
            throw new System.InvalidOperationException(
                $"Could not identify {objectName} at the expected position. Scene was not changed.");
        }

        Rigidbody2D body = platform.GetComponent<Rigidbody2D>();
        if (body == null) body = Undo.AddComponent<Rigidbody2D>(platform);
        Undo.RecordObject(body, "Configure moving platform body");
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.constraints |= RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        MovingPlatform movement = platform.GetComponent<MovingPlatform>();
        if (movement == null) movement = Undo.AddComponent<MovingPlatform>(platform);
        SerializedObject serialized = new SerializedObject(movement);
        serialized.FindProperty("horizontalRange").floatValue = range;
        serialized.FindProperty("moveSpeed").floatValue = speed;
        serialized.ApplyModifiedProperties();
        EditorUtility.SetDirty(platform);
    }
}
