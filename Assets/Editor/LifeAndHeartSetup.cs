using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class LifeAndHeartSetup
{
    private const string HeartPrefabPath = "Assets/Prefabs/Heart.prefab";

    [MenuItem("Tools/Items/Setup Lives and Heart")]
    private static void Setup()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "SampleScene")
        {
            EditorUtility.DisplayDialog("Lives and Heart", "SampleScene을 연 상태에서 실행해 주세요.", "확인");
            return;
        }

        Sprite heartSprite = LoadSprite("Assets/Sprite/Pickups.png", "Pickups_12");
        Sprite headSprite = LoadSprite("Assets/Sprite/Hero.png", "Hero_70");
        if (heartSprite == null || headSprite == null)
        {
            EditorUtility.DisplayDialog("Lives and Heart", "하트 또는 플레이어 얼굴 스프라이트를 찾지 못했습니다.", "확인");
            return;
        }

        GameObject canvas = GameObject.Find("Canvas");
        GameFlowManager flow = Object.FindAnyObjectByType<GameFlowManager>();
        if (canvas == null || flow == null)
        {
            EditorUtility.DisplayDialog("Lives and Heart", "Canvas 또는 GameFlowManager를 찾지 못했습니다.", "확인");
            return;
        }

        Text timer = canvas.GetComponentsInChildren<Text>(true).FirstOrDefault(t => t.name == "TimerText");
        Text score = canvas.GetComponentsInChildren<Text>(true).FirstOrDefault(t => t.name == "ScoreText");
        if (timer == null || score == null)
        {
            EditorUtility.DisplayDialog("Lives and Heart", "TimerText 또는 ScoreText를 찾지 못했습니다.", "확인");
            return;
        }

        GameObject prefab = CreateHeartPrefab(heartSprite);
        if (prefab == null) return;

        Image head = canvas.GetComponentsInChildren<Image>(true).FirstOrDefault(i => i.name == "PlayerHeadIcon");
        if (head == null)
        {
            var headObject = new GameObject("PlayerHeadIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            headObject.transform.SetParent(canvas.transform, false);
            head = headObject.GetComponent<Image>();
        }
        head.sprite = headSprite;
        head.preserveAspect = true;
        head.raycastTarget = false;
        Place(head.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -24f), new Vector2(48f, 48f));

        Text lives = canvas.GetComponentsInChildren<Text>(true).FirstOrDefault(t => t.name == "LivesText");
        if (lives == null)
        {
            var livesObject = new GameObject("LivesText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            livesObject.transform.SetParent(canvas.transform, false);
            lives = livesObject.GetComponent<Text>();
        }
        lives.text = "× 3";
        lives.font = timer.font != null ? timer.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        lives.fontSize = 30;
        lives.fontStyle = FontStyle.Bold;
        lives.color = Color.white;
        lives.alignment = TextAnchor.MiddleLeft;
        lives.raycastTarget = false;
        Outline outline = lives.GetComponent<Outline>();
        if (outline == null) outline = lives.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.8f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
        Place(lives.rectTransform, new Vector2(0f, 1f), new Vector2(84f, -24f), new Vector2(100f, 48f));

        score.alignment = TextAnchor.UpperRight;
        Place(score.rectTransform, new Vector2(1f, 1f), new Vector2(-24f, -72f), new Vector2(260f, 48f));

        SerializedObject flowSettings = new SerializedObject(flow);
        flowSettings.FindProperty("livesText").objectReferenceValue = lives;
        flowSettings.FindProperty("startingLives").intValue = 3;
        flowSettings.ApplyModifiedProperties();

        AddHeartToQuestionBlocks(scene, prefab);

        if (GameObject.Find("Heart") == null)
        {
            GameObject heart = PrefabUtility.InstantiatePrefab(prefab, scene) as GameObject;
            heart.name = "Heart";
            heart.transform.position = new Vector3(-1.8f, -2.4f, 0f);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = head.gameObject;
        EditorUtility.DisplayDialog("Lives and Heart", "목숨 표시와 하트를 추가했습니다. 하트를 먹으면 목숨이 1개 늘어납니다.", "확인");
    }

    private static void AddHeartToQuestionBlocks(Scene scene, GameObject heartPrefab)
    {
        const string blockPrefabPath = "Assets/Prefabs/QuestionBlock.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(blockPrefabPath) != null)
        {
            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(blockPrefabPath);
            try
            {
                AppendHeart(prefabRoot.GetComponent<QuestionBlock>(), heartPrefab);
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, blockPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        foreach (QuestionBlock block in Object.FindObjectsByType<QuestionBlock>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (block.gameObject.scene != scene) continue;
            if (AppendHeart(block, heartPrefab))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(block);
                EditorUtility.SetDirty(block);
            }
        }
    }

    private static bool AppendHeart(QuestionBlock block, GameObject heartPrefab)
    {
        if (block == null) return false;
        SerializedObject settings = new SerializedObject(block);
        SerializedProperty items = settings.FindProperty("possibleItems");
        for (int i = 0; i < items.arraySize; i++)
        {
            if (items.GetArrayElementAtIndex(i).objectReferenceValue == heartPrefab) return false;
        }
        int nextIndex = items.arraySize;
        items.arraySize = nextIndex + 1;
        items.GetArrayElementAtIndex(nextIndex).objectReferenceValue = heartPrefab;
        settings.ApplyModifiedPropertiesWithoutUndo();
        return true;
    }
    private static Sprite LoadSprite(string path, string spriteName)
    {
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault(s => s.name == spriteName);
    }

    private static GameObject CreateHeartPrefab(Sprite sprite)
    {
        GameObject temporary = new GameObject("Heart");
        temporary.transform.localScale = Vector3.one * 0.6f;
        SpriteRenderer renderer = temporary.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 2;
        CircleCollider2D collider = temporary.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        collider.isTrigger = true;
        PickupItem pickup = temporary.AddComponent<PickupItem>();
        SerializedObject settings = new SerializedObject(pickup);
        settings.FindProperty("itemType").enumValueIndex = (int)PickupType.Heart;
        settings.ApplyModifiedPropertiesWithoutUndo();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temporary, HeartPrefabPath);
        Object.DestroyImmediate(temporary);
        return prefab;
    }

    private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}