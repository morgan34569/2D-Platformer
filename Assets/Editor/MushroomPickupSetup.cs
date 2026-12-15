using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MushroomPickupSetup
{
    private const string SpriteSheetPath = "Assets/Sprite/Pickups.png";
    private const string PrefabPath = "Assets/Prefabs/Mushroom.prefab";
    private const float ItemScale = 0.5285f;

    [MenuItem("Tools/Items/Add Mushroom Pickup")]
    private static void AddMushroomPickup()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "SampleScene")
        {
            EditorUtility.DisplayDialog("Mushroom Pickup", "SampleScene을 연 상태에서 실행해 주세요.", "확인");
            return;
        }

        GameObject existing = GameObject.Find("Mushroom");
        if (existing != null)
        {
            EditorUtility.DisplayDialog("Mushroom Pickup", "씬에 Mushroom 오브젝트가 이미 있습니다.", "확인");
            return;
        }

        Sprite mushroomSprite = AssetDatabase.LoadAllAssetsAtPath(SpriteSheetPath)
            .OfType<Sprite>()
            .FirstOrDefault(sprite => sprite.name == "Pickups_1");
        if (mushroomSprite == null)
        {
            EditorUtility.DisplayDialog("Mushroom Pickup", "Pickups.png에서 Pickups_1 버섯 스프라이트를 찾지 못했습니다.", "확인");
            return;
        }

        GameObject temporary = new GameObject("Mushroom");
        temporary.transform.localScale = Vector3.one * ItemScale;

        SpriteRenderer spriteRenderer = temporary.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = mushroomSprite;

        CircleCollider2D trigger = temporary.AddComponent<CircleCollider2D>();
        trigger.radius = 0.43f;
        trigger.isTrigger = true;

        PickupItem pickup = temporary.AddComponent<PickupItem>();
        SerializedObject serializedPickup = new SerializedObject(pickup);
        serializedPickup.FindProperty("itemType").enumValueIndex = (int)PickupType.Mushroom;
        serializedPickup.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temporary, PrefabPath);
        Object.DestroyImmediate(temporary);
        if (prefab == null)
        {
            EditorUtility.DisplayDialog("Mushroom Pickup", "버섯 프리팹을 만들지 못했습니다.", "확인");
            return;
        }

        GameObject instance = PrefabUtility.InstantiatePrefab(prefab, scene) as GameObject;
        instance.name = "Mushroom";
        instance.transform.position = new Vector3(-5.5f, -4.137f, 0f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Selection.activeGameObject = instance;
        EditorUtility.DisplayDialog(
            "Mushroom Pickup",
            "버섯 프리팹을 만들고 시작 구간 바닥에 배치했습니다. 플레이어가 닿으면 버섯을 획득합니다.",
            "확인"
        );
    }
}
