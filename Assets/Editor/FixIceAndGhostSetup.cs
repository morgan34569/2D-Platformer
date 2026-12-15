using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class FixIceAndGhostSetup
{
    [MenuItem("Tools/Platformer/Apply Ice and Ghost Fix")]
    private static void Apply()
    {
        PlayerMovement player = Object.FindFirstObjectByType<PlayerMovement>();
        if (player != null) player.gameObject.tag = "Player";

        int removedFromStoneTiles = 0;
        FallingPlatform[] existing = Object.FindObjectsByType<FallingPlatform>(FindObjectsSortMode.None);
        foreach (FallingPlatform platform in existing)
        {
            if (!platform.gameObject.name.StartsWith("Tiles_20")) continue;
            Rigidbody2D body = platform.GetComponent<Rigidbody2D>();
            Object.DestroyImmediate(platform, true);
            if (body != null) Object.DestroyImmediate(body, true);
            removedFromStoneTiles++;
        }

        int icePlatformsConfigured = 0;
        SpriteRenderer[] renderers = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
        foreach (SpriteRenderer renderer in renderers)
        {
            if (renderer.sprite == null || renderer.sprite.name != "Grounds_23") continue;
            GameObject platform = renderer.gameObject;
            BoxCollider2D surface = platform.GetComponent<BoxCollider2D>();
            if (surface == null) surface = Undo.AddComponent<BoxCollider2D>(platform);
            Vector2 spriteSize = renderer.sprite.bounds.size;
            const float surfaceHeight = 0.14f;
            surface.size = new Vector2(spriteSize.x * 0.92f, surfaceHeight);
            surface.offset = new Vector2(0f, spriteSize.y * 0.5f - surfaceHeight * 0.5f);

            Rigidbody2D body = platform.GetComponent<Rigidbody2D>();
            if (body == null) body = Undo.AddComponent<Rigidbody2D>(platform);
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            if (platform.GetComponent<FallingPlatform>() == null)
                Undo.AddComponent<FallingPlatform>(platform);
            EditorUtility.SetDirty(platform);
            icePlatformsConfigured++;
        }

        const string ghostPrefabPath = "Assets/Prefabs/Ghost.prefab";
        GameObject ghost = PrefabUtility.LoadPrefabContents(ghostPrefabPath);
        if (ghost != null)
        {
            Rigidbody2D ghostBody = ghost.GetComponent<Rigidbody2D>();
            if (ghostBody != null)
            {
                ghostBody.gravityScale = 0f;
                ghostBody.constraints |= RigidbodyConstraints2D.FreezeRotation;
                ghostBody.interpolation = RigidbodyInterpolation2D.Interpolate;
            }

            SpriteRenderer ghostSprite = ghost.GetComponent<SpriteRenderer>();
            if (ghostSprite != null) ghostSprite.sortingOrder = 10;

            GhostAI ai = ghost.GetComponent<GhostAI>();
            if (ai != null)
            {
                SerializedObject serializedAI = new SerializedObject(ai);
                serializedAI.FindProperty("target").objectReferenceValue = null;
                serializedAI.FindProperty("detectionRange").floatValue = 30f;
                serializedAI.FindProperty("stopDistance").floatValue = 4f;
                serializedAI.FindProperty("attackRange").floatValue = 30f;
                serializedAI.FindProperty("attackCooldown").floatValue = 2.5f;
                serializedAI.ApplyModifiedPropertiesWithoutUndo();
            }

            PrefabUtility.SaveAsPrefabAsset(ghost, ghostPrefabPath);
            PrefabUtility.UnloadPrefabContents(ghost);
        }

        Scene activeScene = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        Debug.Log($"고드름 발판 {icePlatformsConfigured}개의 윗면 충돌과 낙하를 설정하고, 네모 타일 {removedFromStoneTiles}개에서 낙하 기능을 제거했습니다. 유령 공격 설정을 저장했습니다.");
    }
}
