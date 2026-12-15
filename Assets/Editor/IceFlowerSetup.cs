using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class IceFlowerSetup
{
    private const string FlowerPath = "Assets/Prefabs/IceFlower.prefab";
    private const string ProjectilePath = "Assets/Prefabs/IceProjectile.prefab";
    private const string BlockPath = "Assets/Prefabs/QuestionBlock.prefab";
    private const string PlayerPath = "Assets/Prefabs/Player.prefab";

    [MenuItem("Tools/Items/Setup Ice Flower")]
    private static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Ice Flower", "플레이 모드를 종료한 뒤 실행해 주세요.", "확인");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "SampleScene")
        {
            EditorUtility.DisplayDialog("Ice Flower", "SampleScene을 연 상태에서 실행해 주세요.", "확인");
            return;
        }

        Sprite flowerSprite = LoadSprite("Assets/Sprite/Pickups.png", "Pickups_5");
        Sprite projectileSprite = LoadSprite("Assets/Sprite/Effects.png", "Effects_8");
        if (flowerSprite == null || projectileSprite == null)
        {
            EditorUtility.DisplayDialog("Ice Flower", "아이스꽃 또는 얼음탄 스프라이트를 찾지 못했습니다.", "확인");
            return;
        }

        GameObject flowerPrefab = CreateFlowerPrefab(flowerSprite);
        GameObject projectilePrefab = CreateProjectilePrefab(projectileSprite);
        if (flowerPrefab == null || projectilePrefab == null) return;

        ConfigurePlayerPrefab(projectilePrefab);
        foreach (PlayerShoot shoot in Object.FindObjectsByType<PlayerShoot>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (shoot.gameObject.scene != scene) continue;
            SetReference(shoot, "iceProjectilePrefab", projectilePrefab);
            PrefabUtility.RecordPrefabInstancePropertyModifications(shoot);
            EditorUtility.SetDirty(shoot);
        }

        GameObject blockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BlockPath);
        if (blockPrefab != null)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(BlockPath);
            try
            {
                AppendItem(root.GetComponent<QuestionBlock>(), flowerPrefab);
                PrefabUtility.SaveAsPrefabAsset(root, BlockPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        foreach (QuestionBlock block in Object.FindObjectsByType<QuestionBlock>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (block.gameObject.scene != scene) continue;
            if (AppendItem(block, flowerPrefab))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(block);
                EditorUtility.SetDirty(block);
            }
        }

        if (GameObject.Find("IceFlower") == null)
        {
            GameObject flower = PrefabUtility.InstantiatePrefab(flowerPrefab, scene) as GameObject;
            flower.name = "IceFlower";
            flower.transform.position = new Vector3(-3.8f, -4.137f, 0f);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Ice Flower", "아이스꽃, 얼음탄, 플레이어 발사 설정과 물음표 상자 목록을 연결했습니다.", "확인");
    }

    private static Sprite LoadSprite(string path, string name)
    {
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault(sprite => sprite.name == name);
    }

    private static GameObject CreateFlowerPrefab(Sprite sprite)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FlowerPath);
        if (prefab != null) return prefab;

        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/FireFlower.prefab");
        GameObject temporary = new GameObject("IceFlower");
        temporary.transform.localScale = Vector3.one * 0.5285f;
        SpriteRenderer renderer = temporary.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 2;
        if (source != null) renderer.sharedMaterial = source.GetComponent<SpriteRenderer>().sharedMaterial;
        CircleCollider2D trigger = temporary.AddComponent<CircleCollider2D>();
        trigger.radius = 0.43f;
        trigger.isTrigger = true;
        PickupItem pickup = temporary.AddComponent<PickupItem>();
        SerializedObject settings = new SerializedObject(pickup);
        settings.FindProperty("itemType").enumValueIndex = (int)PickupType.IceFlower;
        settings.ApplyModifiedPropertiesWithoutUndo();
        prefab = PrefabUtility.SaveAsPrefabAsset(temporary, FlowerPath);
        Object.DestroyImmediate(temporary);
        return prefab;
    }

    private static GameObject CreateProjectilePrefab(Sprite sprite)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ProjectilePath);
        if (prefab != null) return prefab;

        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fireball.prefab");
        GameObject temporary = new GameObject("IceProjectile");
        temporary.layer = LayerMask.NameToLayer("Projectile");
        SpriteRenderer renderer = temporary.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 10;
        if (source != null) renderer.sharedMaterial = source.GetComponent<SpriteRenderer>().sharedMaterial;
        Rigidbody2D body = temporary.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CircleCollider2D trigger = temporary.AddComponent<CircleCollider2D>();
        trigger.radius = 0.35f;
        trigger.isTrigger = true;
        temporary.AddComponent<IceProjectile>();
        prefab = PrefabUtility.SaveAsPrefabAsset(temporary, ProjectilePath);
        Object.DestroyImmediate(temporary);
        return prefab;
    }

    private static void ConfigurePlayerPrefab(GameObject projectilePrefab)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath) == null) return;
        GameObject root = PrefabUtility.LoadPrefabContents(PlayerPath);
        try
        {
            PlayerShoot shoot = root.GetComponent<PlayerShoot>();
            if (shoot != null) SetReference(shoot, "iceProjectilePrefab", projectilePrefab);
            PrefabUtility.SaveAsPrefabAsset(root, PlayerPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void SetReference(Object component, string propertyName, GameObject prefab)
    {
        SerializedObject settings = new SerializedObject(component);
        settings.FindProperty(propertyName).objectReferenceValue = prefab;
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    private static bool AppendItem(QuestionBlock block, GameObject item)
    {
        if (block == null) return false;
        SerializedObject settings = new SerializedObject(block);
        SerializedProperty items = settings.FindProperty("possibleItems");
        for (int i = 0; i < items.arraySize; i++)
        {
            if (items.GetArrayElementAtIndex(i).objectReferenceValue == item) return false;
        }
        int index = items.arraySize;
        items.arraySize = index + 1;
        items.GetArrayElementAtIndex(index).objectReferenceValue = item;
        settings.ApplyModifiedPropertiesWithoutUndo();
        return true;
    }
}