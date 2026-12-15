using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class CoinScoreSetup
{
    private const string SpriteSheetPath = "Assets/Sprite/Pickups.png";
    private const string PrefabPath = "Assets/Prefabs/Coin.prefab";
    private const string CoinSpriteName = "CoinSprite";

    [MenuItem("Tools/Items/Setup Coins and Score")]
    private static void SetupCoinsAndScore()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "SampleScene")
        {
            EditorUtility.DisplayDialog("Coins and Score", "SampleScene을 연 상태에서 실행해 주세요.", "확인");
            return;
        }

        if (!ConfigureCoinSprite()) return;

        Sprite coinSprite = AssetDatabase.LoadAllAssetsAtPath(SpriteSheetPath)
            .OfType<Sprite>()
            .FirstOrDefault(sprite => sprite.name == CoinSpriteName);
        if (coinSprite == null)
        {
            EditorUtility.DisplayDialog("Coins and Score", "코인 스프라이트를 불러오지 못했습니다. 잠시 기다린 뒤 메뉴를 다시 실행해 주세요.", "확인");
            return;
        }

        GameObject coinPrefab = CreateCoinPrefab(coinSprite);
        if (coinPrefab == null) return;

        GameObject canvasObject = GameObject.Find("Canvas");
        GameFlowManager gameFlow = Object.FindAnyObjectByType<GameFlowManager>();
        if (canvasObject == null || gameFlow == null)
        {
            EditorUtility.DisplayDialog("Coins and Score", "Canvas 또는 GameFlowManager를 찾지 못했습니다.", "확인");
            return;
        }

        Text timerText = canvasObject.GetComponentsInChildren<Text>(true)
            .FirstOrDefault(text => text.name == "TimerText");
        Text scoreText = canvasObject.GetComponentsInChildren<Text>(true)
            .FirstOrDefault(text => text.name == "ScoreText");

        if (scoreText == null)
        {
            GameObject scoreObject = new GameObject("ScoreText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            scoreObject.transform.SetParent(canvasObject.transform, false);
            scoreText = scoreObject.GetComponent<Text>();
        }

        scoreText.text = "Score  000000";
        scoreText.font = timerText != null ? timerText.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        scoreText.fontSize = 30;
        scoreText.fontStyle = FontStyle.Bold;
        scoreText.color = Color.white;
        scoreText.alignment = TextAnchor.UpperRight;
        scoreText.raycastTarget = false;
        AddTextOutline(scoreText);
        RectTransform scoreRect = scoreText.rectTransform;
        scoreRect.anchorMin = new Vector2(1f, 1f);
        scoreRect.anchorMax = new Vector2(1f, 1f);
        scoreRect.pivot = new Vector2(1f, 1f);
        scoreRect.anchoredPosition = new Vector2(-24f, -72f);
        scoreRect.sizeDelta = new Vector2(260f, 48f);

        if (timerText != null)
        {
            SerializedObject flowSettings = new SerializedObject(gameFlow);
            int startingSeconds = Mathf.CeilToInt(flowSettings.FindProperty("timeLimit").floatValue);
            timerText.text = $"Time  {startingSeconds / 60:00}:{startingSeconds % 60:00}";
            timerText.fontSize = 30;
            timerText.fontStyle = FontStyle.Bold;
            timerText.color = Color.white;
            timerText.alignment = TextAnchor.UpperRight;
            timerText.raycastTarget = false;
            AddTextOutline(timerText);
            RectTransform timerRect = timerText.rectTransform;
            timerRect.anchorMin = new Vector2(1f, 1f);
            timerRect.anchorMax = new Vector2(1f, 1f);
            timerRect.pivot = new Vector2(1f, 1f);
            timerRect.anchoredPosition = new Vector2(-24f, -24f);
            timerRect.sizeDelta = new Vector2(260f, 48f);
        }

        SerializedObject managerObject = new SerializedObject(gameFlow);
        managerObject.FindProperty("scoreText").objectReferenceValue = scoreText;
        managerObject.ApplyModifiedProperties();

        AddSampleCoins(scene, coinPrefab);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = scoreText.gameObject;

        EditorUtility.DisplayDialog(
            "Coins and Score",
            "점수 표시와 코인 프리팹을 준비하고 시작 구간에 코인 3개를 배치했습니다. 코인 하나당 100점입니다.",
            "확인"
        );
    }

    private static void AddTextOutline(Text text)
    {
        Outline outline = text.GetComponent<Outline>();
        if (outline == null) outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.8f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
    }

    private static bool ConfigureCoinSprite()
    {
        Sprite coinSprite = AssetDatabase.LoadAllAssetsAtPath(SpriteSheetPath)
            .OfType<Sprite>()
            .FirstOrDefault(sprite => sprite.name == CoinSpriteName);
        if (coinSprite != null) return true;

        EditorUtility.DisplayDialog(
            "Coins and Score",
            "Pickups.png의 코인 프레임을 불러오지 못했습니다. 자산 새로고침 후 다시 실행해 주세요.",
            "확인"
        );
        return false;
    }

    private static GameObject CreateCoinPrefab(Sprite coinSprite)
    {
        GameObject temporary = new GameObject("Coin");
        temporary.transform.localScale = Vector3.one * 0.5f;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(temporary.transform, false);
        SpriteRenderer spriteRenderer = visual.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = coinSprite;
        spriteRenderer.sortingOrder = 1;

        CoinVisualAnimation animation = temporary.AddComponent<CoinVisualAnimation>();
        SerializedObject serializedAnimation = new SerializedObject(animation);
        serializedAnimation.FindProperty("visualTransform").objectReferenceValue = visual.transform;
        serializedAnimation.FindProperty("spriteRenderer").objectReferenceValue = spriteRenderer;
        serializedAnimation.ApplyModifiedPropertiesWithoutUndo();

        CircleCollider2D trigger = temporary.AddComponent<CircleCollider2D>();
        trigger.radius = 0.55f;
        trigger.isTrigger = true;

        PickupItem pickup = temporary.AddComponent<PickupItem>();
        SerializedObject serializedPickup = new SerializedObject(pickup);
        serializedPickup.FindProperty("itemType").enumValueIndex = (int)PickupType.Coin;
        serializedPickup.FindProperty("scoreValue").intValue = 100;
        serializedPickup.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temporary, PrefabPath);
        Object.DestroyImmediate(temporary);
        return prefab;
    }

    private static void AddSampleCoins(Scene scene, GameObject prefab)
    {
        string[] names = { "Coin", "Coin (1)", "Coin (2)" };
        Vector3[] positions =
        {
            new Vector3(-7.5f, -3.8f, 0f),
            new Vector3(-3.9f, -3.5f, 0f),
            new Vector3(1.5f, 0.1f, 0f)
        };

        for (int i = 0; i < names.Length; i++)
        {
            if (GameObject.Find(names[i]) != null) continue;
            GameObject coin = PrefabUtility.InstantiatePrefab(prefab, scene) as GameObject;
            coin.name = names[i];
            coin.transform.position = positions[i];
        }
    }
}

