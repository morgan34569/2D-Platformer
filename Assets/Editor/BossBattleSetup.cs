using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BossBattleSetup
{
    [MenuItem("Tools/Boss/Set Up Boss Battle")]
    public static void SetUp()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Stop Play mode before setting up the boss.");
            return;
        }
        EditorSceneManager.SaveOpenScenes();
        if (EditorSceneManager.GetActiveScene().path != "Assets/Scenes/BossStage.unity")
            EditorSceneManager.OpenScene("Assets/Scenes/BossStage.unity");

        GameObject floor = GameObject.Find("BossArenaFloor");
        PlayerMovement player = Object.FindAnyObjectByType<PlayerMovement>();
        if (floor == null || player == null) throw new System.InvalidOperationException("Boss arena floor or player missing.");
        Physics2D.SyncTransforms();
        Bounds bounds = floor.GetComponent<Collider2D>().bounds;
        float ground = bounds.max.y + 0.025f;
        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprite/Boss.png").OfType<Sprite>().ToArray();
        GameObject boss = GameObject.Find("Boss_0");
        if (boss == null) boss = GameObject.Find("Boss");
        if (boss == null) boss = new GameObject("Boss");
        boss.name = "Boss";
        boss.layer = LayerMask.NameToLayer("Enemy");
        boss.tag = "Enemy";
        boss.transform.position = new Vector3(bounds.center.x + bounds.size.x * 0.25f, ground, 0f);
        boss.transform.localScale = Vector3.one;
        SpriteRenderer visual = GetOrAdd<SpriteRenderer>(boss);
        const string previewPath = "Assets/Sprite/BossIdlePreview.asset";
        Sprite preview = AssetDatabase.LoadAssetAtPath<Sprite>(previewPath);
        if (preview == null)
        {
            Sprite strip = sprites.First(sprite => sprite.name == "Boss_1");
            Rect rect = strip.rect;
            rect.width /= 4f;
            preview = Sprite.Create(strip.texture, rect, new Vector2(0.5f, 0.08f), 50f, 0, SpriteMeshType.FullRect);
            preview.name = "Boss Idle Preview";
            AssetDatabase.CreateAsset(preview, previewPath);
        }
        visual.sprite = preview;
        visual.sortingOrder = 6;
        visual.sharedMaterial = player.GetComponent<SpriteRenderer>().sharedMaterial;
        Rigidbody2D body = GetOrAdd<Rigidbody2D>(boss);
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 3f;
        body.mass = 10f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        BoxCollider2D hitbox = GetOrAdd<BoxCollider2D>(boss);
        hitbox.size = new Vector2(1.6f, 2.25f);
        hitbox.offset = new Vector2(0f, 1.125f);
        hitbox.isTrigger = false;
        EnemyHealth ordinaryHealth = boss.GetComponent<EnemyHealth>();
        if (ordinaryHealth != null) Object.DestroyImmediate(ordinaryHealth);
        BossController controller = GetOrAdd<BossController>(boss);
        SerializedObject serialized = new SerializedObject(controller);
        SetSprite(serialized, "idleStrip", sprites, "Boss_1");
        SetSprite(serialized, "walkStrip", sprites, "Boss_2");
        SetSprite(serialized, "runStrip", sprites, "Boss_3");
        SetSprite(serialized, "jumpStrip", sprites, "Boss_5");
        SetSprite(serialized, "deathStrip", sprites, "Boss_14");
        GameObject fireball = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fireball.prefab");
        serialized.FindProperty("projectileSprite").objectReferenceValue = fireball.GetComponent<SpriteRenderer>().sprite;
        serialized.FindProperty("arenaLeft").floatValue = bounds.min.x + 1.5f;
        serialized.FindProperty("arenaRight").floatValue = bounds.max.x - 1.5f;
        serialized.FindProperty("groundY").floatValue = ground;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        player.transform.position = new Vector3(bounds.min.x + 2f, ground + 1.1f, 0f);
        Camera camera = Camera.main;
        if (camera != null)
        {
            camera.transform.position = new Vector3(bounds.center.x, ground + 4.5f, -10f);
            camera.orthographicSize = Mathf.Max(6.5f, (bounds.size.x + 1.5f) / (2f * camera.aspect));
            CameraFollow follow = camera.GetComponent<CameraFollow>();
            if (follow != null)
            {
                SerializedObject cameraSettings = new SerializedObject(follow);
                cameraSettings.FindProperty("target").objectReferenceValue = null;
                cameraSettings.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        MakeWall("BossArenaLeftWall", bounds.min.x, ground);
        MakeWall("BossArenaRightWall", bounds.max.x, ground);
        AddPickup("Boss FireFlower", "Assets/Prefabs/FireFlower.prefab", bounds.min.x + 4f, ground + 0.5f);
        AddPickup("Boss IceFlower", "Assets/Prefabs/IceFlower.prefab", bounds.min.x + 5.5f, ground + 0.5f);
        GameFlowManager flow = Object.FindAnyObjectByType<GameFlowManager>();
        SerializedObject flowSettings = new SerializedObject(flow);
        flowSettings.FindProperty("timeLimit").floatValue = 180f;
        flowSettings.FindProperty("nextSceneName").stringValue = "";
        flowSettings.ApplyModifiedPropertiesWithoutUndo();
        LevelGoal goal = Object.FindAnyObjectByType<LevelGoal>();
        if (goal != null)
        {
            goal.enabled = false;
            goal.GetComponent<Collider2D>().enabled = false;
        }
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Selection.activeGameObject = boss;
        Debug.Log("Boss battle ready: volley, charge, slam; 24 HP; fire/ice/stomp damage; defeat clears the game.");
    }

    private static T GetOrAdd<T>(GameObject obj) where T : Component
    {
        T component = obj.GetComponent<T>();
        return component != null ? component : obj.AddComponent<T>();
    }

    private static void SetSprite(SerializedObject target, string field, Sprite[] sprites, string name)
    {
        target.FindProperty(field).objectReferenceValue = sprites.First(sprite => sprite.name == name);
    }

    private static void MakeWall(string name, float x, float y)
    {
        GameObject wall = GameObject.Find(name);
        if (wall == null) wall = new GameObject(name);
        wall.layer = LayerMask.NameToLayer("Ground");
        wall.transform.position = new Vector3(x, y + 5f, 0f);
        BoxCollider2D collider = GetOrAdd<BoxCollider2D>(wall);
        collider.size = new Vector2(0.3f, 12f);
    }

    private static void AddPickup(string name, string path, float x, float y)
    {
        if (GameObject.Find(name) != null) return;
        GameObject pickup = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
        pickup.name = name;
        pickup.transform.position = new Vector3(x, y, 0f);
    }

    [MenuItem("Tools/Boss/Test Fireball Hit")]
    public static void TestFireball()
    {
        if (!EditorApplication.isPlaying) return;
        BossController boss = Object.FindAnyObjectByType<BossController>();
        if (boss == null) return;
        GameObject projectile = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fireball.prefab"),
            boss.transform.position + new Vector3(-2f, 1f, 0f), Quaternion.identity);
        projectile.GetComponent<FireballProjectile>().Launch(1f);
    }

    [MenuItem("Tools/Boss/Test Ice Hit")]
    public static void TestIce()
    {
        if (!EditorApplication.isPlaying) return;
        BossController boss = Object.FindAnyObjectByType<BossController>();
        if (boss == null) return;
        GameObject projectile = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/IceProjectile.prefab"),
            boss.transform.position + new Vector3(-2f, 1f, 0f), Quaternion.identity);
        projectile.GetComponent<IceProjectile>().Launch(1f);
    }
}

