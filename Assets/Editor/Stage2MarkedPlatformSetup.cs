using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
public static class Stage2MarkedPlatformSetup
{
    static readonly float[] red = {14,20,37,44,47,55,77,96,104,115.5f,128,136,157,167};
    static readonly float[] blue = {39,49,68,86,162};
    static readonly float[] green = {34,54,52,100,112};
    [MenuItem("Tools/Stages/Apply Marked Stage2 Platforms #F8")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying) return;
        EditorSceneManager.SaveOpenScenes();
        if (EditorSceneManager.GetActiveScene().path != "Assets/Scenes/Stage2.unity") throw new Exception("Open Stage2 first.");
        var candidates = Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None)
            .Where(c => !c.isTrigger && c.gameObject.layer == LayerMask.NameToLayer("Ground") && c.GetComponent<SpriteRenderer>() != null && c.size.x < 5).ToArray();
        Func<float, GameObject> at = x => {
            var matches = candidates.Where(c => Mathf.Abs(c.transform.position.x - x) < 0.7f).ToArray();
            if (matches.Length != 1) throw new Exception("Ambiguous marked platform at x=" + x + " count=" + matches.Length);
            return matches[0].gameObject;
        };
        // Resolve all marks before making any changes.
        var r = red.Select(at).ToArray(); var b = blue.Select(at).ToArray(); var g = green.Select(at).ToArray(); var yellow = at(144.5f);
        const string backup = "Assets/Scenes/Stage2-before-platform-markups.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(backup) == null) AssetDatabase.CopyAsset("Assets/Scenes/Stage2.unity", backup);
        foreach (var o in r)
        {
            RemoveMotion(o); o.AddComponent<SeesawPlatform>(); o.name = "Seesaw - " + o.name;
            var body = o.GetComponent<Rigidbody2D>(); if (body == null) body = o.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic; body.gravityScale = 0; body.constraints = RigidbodyConstraints2D.None;
        }
        foreach (var o in b)
        {
            RemoveMotion(o); o.AddComponent<DisappearingPlatform>(); o.name = "Disappearing - " + o.name;
            var body = o.GetComponent<Rigidbody2D>();
            if (body != null) { body.bodyType = RigidbodyType2D.Kinematic; body.gravityScale = 0; }
        }
        foreach (var o in g) Object.DestroyImmediate(o);
        RemoveMotion(yellow); var motion = yellow.AddComponent<MovingPlatform>();
        var data = new SerializedObject(motion); data.FindProperty("verticalMotion").boolValue = true;
        data.FindProperty("horizontalRange").floatValue = 2; data.FindProperty("moveSpeed").floatValue = 1.5f; data.ApplyModifiedPropertiesWithoutUndo();
        yellow.name = "Vertical elevator - final tower";
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene()); EditorSceneManager.SaveOpenScenes();
        System.IO.File.WriteAllText("Assets/MarkedPlatformApplyReport.txt", "Applied: 14 seesaws, 5 disappearing platforms, 5 deleted, 1 vertical elevator.");
        AssetDatabase.SaveAssets(); Debug.Log("Marked Stage2 platforms applied.");
    }
    static void RemoveMotion(GameObject o)
    {
        foreach (var c in o.GetComponents<MovingPlatform>()) Object.DestroyImmediate(c);
        foreach (var c in o.GetComponents<FallingPlatform>()) Object.DestroyImmediate(c);
        foreach (var c in o.GetComponents<SeesawPlatform>()) Object.DestroyImmediate(c);
        foreach (var c in o.GetComponents<DisappearingPlatform>()) Object.DestroyImmediate(c);
    }
}

