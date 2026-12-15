using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Integration checks run only in Play mode; scene assets are never changed.
public static class BossBattleChecks
{
    [MenuItem("Tools/Boss/Run Battle Checks _F9")]
    public static void Run()
    {
        if (!EditorApplication.isPlaying) return;
        BossController boss = Object.FindAnyObjectByType<BossController>();
        PlayerMovement player = Object.FindAnyObjectByType<PlayerMovement>();
        if (boss == null || player == null) return;
        Rigidbody2D playerBody = player.GetComponent<Rigidbody2D>();
        Collider2D playerCollider = player.GetComponent<Collider2D>();
        playerBody.simulated = false;
        playerCollider.enabled = false;
        double started = EditorApplication.timeSinceStartup;
        float initialHealth = boss.CurrentHealth;
        bool fired = false, fireChecked = false, iced = false, iceChecked = false, defeated = false;
        bool firePass = false, icePass = false, slowPass = false;
        var patterns = new HashSet<string>();
        bool sawSpikes = false, sawItems = false, sawBreath = false, forcedSlam = false, noWarnings = true, slamSprite = false;
        EditorApplication.CallbackFunction tick = null;
        tick = () =>
        {
            if (!EditorApplication.isPlaying || boss == null)
            {
                EditorApplication.update -= tick;
                return;
            }
            double elapsed = EditorApplication.timeSinceStartup - started;
            patterns.Add(boss.CurrentPattern);
            if (iceChecked && elapsed < 3 && boss.CurrentPattern == "HighJump") forcedSlam = true;
            noWarnings &= GameObject.Find("Boss Attack Warning") == null;
            if (boss.CurrentPattern == "Impact") slamSprite |= boss.GetComponent<SpriteRenderer>().sprite.rect.x >= 815f;
            sawSpikes |= GameObject.Find("Boss Falling Spike") != null;
            sawItems |= GameObject.Find("Boss Falling Pickup") != null;
            sawBreath |= GameObject.Find("Boss Flame Breath") != null;
            if (elapsed > 0.3 && !fired)
            {
                fired = true;
                BossBattleSetup.TestFireball();
            }
            if (elapsed > 1 && !fireChecked)
            {
                fireChecked = true;
                firePass = boss.CurrentHealth == initialHealth - 1;
            }
            if (elapsed > 1.2 && !iced)
            {
                iced = true;
                BossBattleSetup.TestIce();
            }
            if (elapsed > 2 && !iceChecked)
            {
                iceChecked = true;
                icePass = boss.CurrentHealth == initialHealth - 1.5f;
                slowPass = boss.IsSlowed;
                boss.TakeDamage(Mathf.Max(0, boss.CurrentHealth - 5));
            }
            if (elapsed > 32 && !defeated)
            {
                defeated = true;
                boss.TakeDamage(boss.CurrentHealth);
            }
            if (elapsed <= 34) return;
            EditorApplication.update -= tick;
            if (playerBody != null) playerBody.simulated = true;
            if (playerCollider != null) playerCollider.enabled = true;
            string report = $"Half HP immediate slam: {forcedSlam}, No range warnings: {noWarnings}, Slam sprite: {slamSprite}\nSpikes: {sawSpikes}, Items: {sawItems}, Breath: {sawBreath}, Cleanup: {Object.FindObjectsByType<BossPatternHazard>(FindObjectsSortMode.None).Length == 0}\nFire collision damage: {firePass}\nIce collision damage: {icePass}\nIce slow: {slowPass}\nPatterns: {string.Join(", ", patterns)}\nDefeat and pause: {boss.IsDefeated && Time.timeScale == 0f}\n";
            File.WriteAllText(Path.Combine(Application.dataPath, "BossBattleCheckReport.txt"), report);
            Debug.Log(report);
        };
        EditorApplication.update += tick;
        Debug.Log("Running boss battle integration checks for 34 seconds.");
    }
    [MenuItem("Tools/Boss/Check Stomp And Reset _F8")]
    public static void CheckStomp()
    {
        if (!EditorApplication.isPlaying) return;
        BossController boss = Object.FindAnyObjectByType<BossController>();
        PlayerMovement player = Object.FindAnyObjectByType<PlayerMovement>();
        if (boss == null || player == null) return;
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        Collider2D collider = player.GetComponent<Collider2D>();
        float footOffset = collider.bounds.min.y - body.position.y;
        body.simulated = false;
        collider.enabled = false;
        double started = EditorApplication.timeSinceStartup;
        double dropped = -1;
        float before = 0;
        EditorApplication.CallbackFunction tick = null;
        tick = () =>
        {
            if (!EditorApplication.isPlaying || boss == null)
            {
                EditorApplication.update -= tick;
                return;
            }
            double now = EditorApplication.timeSinceStartup;
            if (dropped < 0 && boss.CurrentPattern == "Recovery")
            {
                before = boss.CurrentHealth;
                collider.enabled = true;
                body.simulated = true;
                Physics2D.SyncTransforms();

                float top = boss.GetComponent<Collider2D>().bounds.max.y;
                body.position = new Vector2(boss.transform.position.x, top + 0.7f - footOffset);
                body.linearVelocity = Vector2.down * 3f;
                dropped = Time.time;
            }
            if (dropped >= 0 && Time.time - dropped > 0.8)
            {
                float after = boss.CurrentHealth;
                bool stomp = after == before - 1;
                player.GetComponent<PlayerRespawn>().Respawn();
                bool reset = boss.CurrentHealth == 10 && boss.CurrentPattern == "Idle";
                string report = $"Physical stomp damage: {stomp} ({before} -> {after})\nRespawn resets boss: {reset}\n";
                File.WriteAllText(Path.Combine(Application.dataPath, "BossStompCheckReport.txt"), report);
                Debug.Log(report);
                EditorApplication.update -= tick;
            }
            else if (now - started > 20)
            {
                body.simulated = true;
                collider.enabled = true;
                EditorApplication.update -= tick;
                Debug.LogError("Stomp check timed out.");
            }
        };
        EditorApplication.update += tick;
    }}








