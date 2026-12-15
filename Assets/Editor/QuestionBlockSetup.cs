using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class QuestionBlockSetup
{
    private const string SpriteSheetPath = "Assets/Sprite/Grounds.png";
    private const string QuestionBlockPrefabPath = "Assets/Prefabs/QuestionBlock.prefab";
    private const string MushroomPrefabPath = "Assets/Prefabs/Mushroom.prefab";
    private const string FireFlowerPrefabPath = "Assets/Prefabs/FireFlower.prefab";
    private const string HeartPrefabPath = "Assets/Prefabs/Heart.prefab";
    private const string IceFlowerPrefabPath = "Assets/Prefabs/IceFlower.prefab";

    [MenuItem("Tools/Items/Setup Question Blocks")]
    private static void SetupQuestionBlocks()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "SampleScene")
        {
            EditorUtility.DisplayDialog("Question Blocks", "SampleScene을 연 상태에서 실행해 주세요.", "확인");
            return;
        }

        Sprite questionSprite = AssetDatabase.LoadAllAssetsAtPath(SpriteSheetPath)
            .OfType<Sprite>()
            .FirstOrDefault(sprite => sprite.name == "Grounds_5");
        GameObject mushroomPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MushroomPrefabPath);
        GameObject fireFlowerInScene = GameObject.Find("FireFlower");
        if (questionSprite == null || mushroomPrefab == null || fireFlowerInScene == null)
        {
            EditorUtility.DisplayDialog(
                "Question Blocks",
                "Grounds_5 물음표 스프라이트, Mushroom 프리팹, 씬의 FireFlower 오브젝트를 찾지 못했습니다.",
                "확인"
            );
            return;
        }

        GameObject fireFlowerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(FireFlowerPrefabPath);
        if (fireFlowerPrefab == null)
        {
            fireFlowerPrefab = PrefabUtility.SaveAsPrefabAsset(fireFlowerInScene, FireFlowerPrefabPath);
        }
        if (fireFlowerPrefab == null)
        {
            EditorUtility.DisplayDialog("Question Blocks", "FireFlower 프리팹을 만들지 못했습니다.", "확인");
            return;
        }

        GameObject heartPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HeartPrefabPath);
        GameObject iceFlowerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(IceFlowerPrefabPath);

        GameObject temporary = new GameObject("QuestionBlock");
        temporary.transform.localScale = Vector3.one * 0.7733f;
        SpriteRenderer renderer = temporary.AddComponent<SpriteRenderer>();
        renderer.sprite = questionSprite;
        renderer.sortingOrder = 2;
        BoxCollider2D box = temporary.AddComponent<BoxCollider2D>();
        box.size = questionSprite.bounds.size * 0.95f;
        QuestionBlock block = temporary.AddComponent<QuestionBlock>();
        ConfigureBlock(block, mushroomPrefab, fireFlowerPrefab, heartPrefab, iceFlowerPrefab);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temporary, QuestionBlockPrefabPath);
        Object.DestroyImmediate(temporary);
        if (prefab == null)
        {
            EditorUtility.DisplayDialog("Question Blocks", "QuestionBlock 프리팹을 만들지 못했습니다.", "확인");
            return;
        }

        SpriteRenderer[] sceneQuestionBlocks = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)
            .Where(spriteRenderer => spriteRenderer.gameObject.scene == scene &&
                                    spriteRenderer.sprite != null &&
                                    spriteRenderer.sprite.name == "Grounds_5")
            .ToArray();

        foreach (SpriteRenderer sceneRenderer in sceneQuestionBlocks)
        {
            BoxCollider2D sceneBox = sceneRenderer.GetComponent<BoxCollider2D>();
            if (sceneBox == null)
            {
                sceneBox = sceneRenderer.gameObject.AddComponent<BoxCollider2D>();
            }
            sceneBox.isTrigger = false;
            sceneBox.size = questionSprite.bounds.size * 0.95f;

            QuestionBlock sceneBlock = sceneRenderer.GetComponent<QuestionBlock>();
            if (sceneBlock == null)
            {
                sceneBlock = sceneRenderer.gameObject.AddComponent<QuestionBlock>();
            }
            ConfigureBlock(sceneBlock, mushroomPrefab, fireFlowerPrefab, heartPrefab, iceFlowerPrefab);
            PrefabUtility.RecordPrefabInstancePropertyModifications(sceneBlock);
            EditorUtility.SetDirty(sceneRenderer.gameObject);
        }

        AssetDatabase.SaveAssets();
        if (sceneQuestionBlocks.Length > 0)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        Selection.activeObject = prefab;
        EditorUtility.DisplayDialog(
            "Question Blocks",
            $"물음표 박스 프리팹을 만들고 씬의 기존 물음표 박스 {sceneQuestionBlocks.Length}개에도 기능을 연결했습니다. 머리로 아래를 치면 버섯, 불꽃꽃, 하트 또는 아이스꽃이 무작위로 나오며, 한 번 사용하면 다시 나오지 않습니다.",
            "확인"
        );
    }

    private static void ConfigureBlock(QuestionBlock block, GameObject mushroom, GameObject fireFlower, GameObject heart, GameObject iceFlower)
    {
        SerializedObject serializedBlock = new SerializedObject(block);
        SerializedProperty items = serializedBlock.FindProperty("possibleItems");
        items.arraySize = 2 + (heart != null ? 1 : 0) + (iceFlower != null ? 1 : 0);
        items.GetArrayElementAtIndex(0).objectReferenceValue = mushroom;
        items.GetArrayElementAtIndex(1).objectReferenceValue = fireFlower;
        int next = 2;
        if (heart != null) items.GetArrayElementAtIndex(next++).objectReferenceValue = heart;
        if (iceFlower != null) items.GetArrayElementAtIndex(next).objectReferenceValue = iceFlower;
        serializedBlock.ApplyModifiedPropertiesWithoutUndo();
    }
}