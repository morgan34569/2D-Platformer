using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class BossAdvancedSetup
{
    [MenuItem("Tools/Boss/Upgrade Advanced Patterns _F7")]
    public static void Upgrade()
    {
        if (EditorApplication.isPlaying) return;
        BossController boss = Object.FindAnyObjectByType<BossController>();
        if (boss == null) { Debug.LogError("Open BossStage first."); return; }
        var sprites = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprite/Boss.png").OfType<Sprite>().ToArray();
        var data = new SerializedObject(boss);
        data.FindProperty("breathStrip").objectReferenceValue = sprites.First(s => s.name == "Boss_8");
        data.FindProperty("fallingSpikeSprite").objectReferenceValue = sprites.First(s => s.name == "Boss_23");
        var items = data.FindProperty("rainPickupPrefabs");
        string[] names = { "Mushroom", "FireFlower", "IceFlower", "Heart" };
        items.arraySize = names.Length;
        for (int i = 0; i < names.Length; i++)
            items.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + names[i] + ".prefab");
        data.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(boss.gameObject.scene);
        EditorSceneManager.SaveScene(boss.gameObject.scene);
        Debug.Log("Advanced boss patterns connected and saved.");
    }
}
