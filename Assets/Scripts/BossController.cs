using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class BossController : MonoBehaviour
{
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private float walkSpeed = 1.8f;
    [SerializeField] private float chargeSpeed = 8f;
    [SerializeField] private float jumpForce = 11f;
    [SerializeField] private float arenaLeft = -8.5f;
    [SerializeField] private float arenaRight = 8.5f;
    [SerializeField] private float groundY = -4.33f;
    [SerializeField] private Sprite idleStrip;
    [SerializeField] private Sprite walkStrip;
    [SerializeField] private Sprite runStrip;
    [SerializeField] private Sprite jumpStrip;
    [SerializeField] private Sprite deathStrip;
    [SerializeField] private Sprite projectileSprite;

    [Header("Advanced patterns")]
    [SerializeField] private float highJumpForce = 19f;
    [SerializeField] private float breathLength = 6.5f;
    [SerializeField] private float breathDuration = 2.6f;
    [SerializeField] private Sprite breathStrip;
    [SerializeField] private Sprite fallingSpikeSprite;
    [SerializeField] private GameObject[] rainPickupPrefabs;

    private enum Phase { Idle, Walk, Warning, Volley, Charge, Jump, Recovery, Dead, HighJump, Rain, Breath, Impact }
    private Phase phase;
    private Rigidbody2D body;
    private BoxCollider2D hitbox;
    private SpriteRenderer visual;
    private PlayerMovement player;
    private PlayerRespawn respawn;
    private GameFlowManager flow;
    private Sprite[][] frames;
    private readonly List<BossProjectile> projectiles = new List<BossProjectile>();
    private readonly List<GameObject> patternObjects = new List<GameObject>();
    private Sprite[] breathPoses;
    private Sprite[] breathFlames;
    private Sprite[] slamFrames;
    private bool halfHealthTriggered;
    private bool halfHealthPending;
    private bool slamFalling;
    private float phaseStarted;
    private Sprite centeredSpike;
    private int rainCycles;
    private Vector2 home;
    private Vector3 normalScale;
    private float health;
    private float desiredSpeed;
    private float facing = -1f;
    private float slowedUntil;
    private float slowFactor = 1f;
    private float flashUntil;
    private float nextContactTime;
    private float nextStompTime;
    private Sprite hudSprite;
    private Image healthFill;
    private TMP_Text healthLabel;
    private TMP_Text patternLabel;
    private GameObject hud;
    private bool Enraged => health <= maxHealth / 2;
    public bool IsDefeated => phase == Phase.Dead;
    public float CurrentHealth => health;
    public string CurrentPattern => phase.ToString();
    public bool IsSlowed => Time.time < slowedUntil;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<BoxCollider2D>();
        visual = GetComponent<SpriteRenderer>();
        home = body.position;
        normalScale = transform.localScale;
        health = maxHealth;
        if (breathStrip != null)
        {
            breathPoses = CropFrames(breathStrip, new[] { 0f, 122f, 249f, 394f }, new[] { 115f, 115f, 115f, 96f }, new Vector2(0.5f, 0.08f));
            breathFlames = CropFrames(breathStrip, new[] { 491f }, new[] { 125f }, new Vector2(0.5f, 0.5f));
            // The ground-slam row sits directly to the right of the fire-breath row.
            Sprite slamStrip = Sprite.Create(breathStrip.texture, new Rect(815f, 499f, 702f, 115f), Vector2.zero, 50f);
            slamFrames = CropFrames(slamStrip, new[] { 0f, 112f, 222f, 336f, 461f, 577f }, new[] { 109f, 109f, 114f, 119f, 119f, 125f }, new Vector2(0.5f, 0.08f));
            Destroy(slamStrip);
        }
        if (fallingSpikeSprite != null) centeredSpike = Sprite.Create(fallingSpikeSprite.texture, fallingSpikeSprite.rect, new Vector2(0.5f, 0.5f), fallingSpikeSprite.pixelsPerUnit);
        frames = new[] { Slice(idleStrip, 4), Slice(walkStrip, 4), Slice(runStrip, 3),
                         Slice(jumpStrip, 3), Slice(deathStrip, 4) };
    }

    private void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        flow = FindAnyObjectByType<GameFlowManager>();
        if (player != null)
        {
            respawn = player.GetComponent<PlayerRespawn>();
            if (respawn != null) respawn.Respawned += ResetBattle;
        }
        CreateHud();
        StartCoroutine(Battle());
    }

    private void FixedUpdate()
    {
        if (IsDefeated) return;
        float speed = desiredSpeed * (Time.time < slowedUntil ? slowFactor : 1f);
        if ((body.position.x <= arenaLeft && speed < 0f) ||
            (body.position.x >= arenaRight && speed > 0f)) speed = 0f;
        body.linearVelocity = new Vector2(speed, body.linearVelocity.y);
        if (Mathf.Abs(speed) > 0.1f) facing = Mathf.Sign(speed);
    }

    private void Update()
    {
        if (halfHealthPending && !IsDefeated)
        {
            halfHealthPending = false;
            StopAllCoroutines();
            ClearProjectiles();
            StartCoroutine(HalfHealthSlam());
        }
        if (frames == null) return;
        int clip = phase == Phase.Dead ? 4 : (phase == Phase.Jump || phase == Phase.HighJump) ? 3 :
                   phase == Phase.Charge ? 2 : phase == Phase.Walk ? 1 : 0;
        Sprite[] animation = frames[clip];
        if (animation.Length > 0)
            visual.sprite = animation[Mathf.FloorToInt(Time.time * (clip == 2 ? 10f : 6f)) % animation.Length];
        if (phase == Phase.Breath && breathPoses != null)
            visual.sprite = breathPoses[3];
        if ((phase == Phase.Jump || phase == Phase.HighJump) && slamFrames != null)
            visual.sprite = slamFrames[slamFalling ? 2 : Mathf.Min(1, (int)((Time.time - phaseStarted) * 8f))];
        if (phase == Phase.Impact && slamFrames != null)
            visual.sprite = slamFrames[Mathf.Min(5, 3 + (int)((Time.time - phaseStarted) * 8f))];
        visual.flipX = facing < 0f;
        Color tint = phase == Phase.Warning ? new Color(1f, 0.6f, 0.3f) :
                     phase == Phase.Recovery ? new Color(0.8f, 1f, 0.65f) : Color.white;
        if (Time.time < slowedUntil) tint = new Color(0.35f, 0.7f, 1f);
        if (Time.time < flashUntil) tint = new Color(1f, 0.45f, 0.45f);
        if (!IsDefeated) visual.color = tint;
        if (healthFill != null)
        {
            healthFill.fillAmount = (float)health / maxHealth;
            healthFill.color = Enraged ? new Color(1f, 0.25f, 0.1f) : new Color(0.85f, 0.1f, 0.15f);
            healthLabel.text = $"BOSS  {health:0.#} / {maxHealth}";
        }
    }

    private IEnumerator Battle(bool skipIntro = false)
    {
        if (!skipIntro)
        {
            SetPhase(Phase.Idle, "GET READY");
            yield return new WaitForSeconds(2f);
        }
        int attack = 0;
        while (!IsDefeated)
        {
            FacePlayer();
            SetPhase(Phase.Walk, Enraged ? "ENRAGED" : "APPROACH");
            desiredSpeed = facing * walkSpeed;
            yield return new WaitForSeconds(Enraged ? 0.55f : 0.9f);
            desiredSpeed = 0f;
            if (attack % 5 == 0) yield return Volley();
            else if (attack % 5 == 1) yield return Charge();
            else if (attack % 5 == 2) yield return HighSlamRain();
            else if (attack % 5 == 3) yield return FlameBreath();
            else yield return Slam();
            attack++;
            desiredSpeed = 0f;
            SetPhase(Phase.Recovery, "OPENING - STOMP!");
            yield return new WaitForSeconds(Enraged ? 1.1f : 1.6f);
        }
    }

    private IEnumerator HalfHealthSlam()
    {
        desiredSpeed = 0f;
        yield return HighSlamRain();
        SetPhase(Phase.Recovery, "OPENING - STOMP!");
        yield return new WaitForSeconds(1.1f);
        yield return Battle(true);
    }

    private IEnumerator Warn(string message, float duration)
    {
        FacePlayer();
        desiredSpeed = 0f;
        SetPhase(Phase.Warning, message);
        yield return new WaitForSeconds(duration);
    }

    private IEnumerator Volley()
    {
        yield return Warn("FIREBALLS - JUMP!", 0.8f);
        SetPhase(Phase.Volley, "FIREBALLS");
        int count = Enraged ? 5 : 3;
        for (int i = 0; i < count; i++)
        {
            FacePlayer();
            Vector2 position = new Vector2(body.position.x + facing * 1.35f, groundY + 0.65f);
            SpawnProjectile(position, new Vector2(facing, 0f), Enraged ? 7f : 5.5f, false);
            yield return new WaitForSeconds(Enraged ? 0.32f : 0.45f);
        }
    }

    private IEnumerator Charge()
    {
        yield return Warn("CHARGE - JUMP OVER!", 1f);
        SetPhase(Phase.Charge, "CHARGE");
        desiredSpeed = facing * chargeSpeed * (Enraged ? 1.15f : 1f);
        yield return new WaitForSeconds(0.85f);
        desiredSpeed = 0f;
    }

    private IEnumerator Slam()
    {
        yield return Warn("SLAM - WATCH THE GROUND!", 0.85f);
        float targetX = player != null ? Mathf.Clamp(player.transform.position.x, arenaLeft, arenaRight) : body.position.x;
        desiredSpeed = Mathf.Clamp((targetX - body.position.x) / 0.75f, -6f, 6f);
        slamFalling = false;
        SetPhase(Phase.Jump, "SLAM");
        body.linearVelocity = new Vector2(desiredSpeed, jumpForce);
        yield return new WaitForSeconds(0.25f);
        float timeout = Time.time + 2f;
        while (Time.time < timeout &&
               (body.position.y > groundY + 0.12f || body.linearVelocity.y > 0.1f))
        { slamFalling = body.linearVelocity.y <= 0f; yield return null; }
        SetPhase(Phase.Impact, "");
        yield return new WaitForSeconds(0.4f);
        desiredSpeed = 0f;
        SpawnProjectile(new Vector2(body.position.x - 1.3f, groundY + 0.28f), Vector2.left, Enraged ? 7f : 5f, true);
        SpawnProjectile(new Vector2(body.position.x + 1.3f, groundY + 0.28f), Vector2.right, Enraged ? 7f : 5f, true);
    }

    private IEnumerator HighSlamRain()
    {
        slamFalling = false;
        float center = (arenaLeft + arenaRight) * 0.5f;
        desiredSpeed = Mathf.Clamp((center - body.position.x) / 1.1f, -5f, 5f);
        SetPhase(Phase.HighJump, "HIGH SLAM");
        body.linearVelocity = new Vector2(desiredSpeed, highJumpForce);
        yield return new WaitForSeconds(0.2f);
        float timeout = Time.time + 2f;
        while (body.linearVelocity.y > 0.1f && Time.time < timeout) yield return null;
        desiredSpeed = 0f;
        slamFalling = true;
        body.linearVelocity = new Vector2(0f, -22f);
        timeout = Time.time + 2f;
        while (body.position.y > groundY + 0.12f && Time.time < timeout) yield return null;

        SetPhase(Phase.Impact, "");
        yield return new WaitForSeconds(0.4f);
        SetPhase(Phase.Rain, "");
        int count = Enraged ? 5 : 4;
        float start = arenaLeft + 0.4f;
        float end = arenaRight - 0.4f;
        float spacing = (end - start) / (count - 1);
        float firstItemX = start + spacing * 0.5f;
        float secondItemX = end - spacing * 0.5f;
        for (int i = 0; i < count; i++)
        {
            if (fallingSpikeSprite != null)
                Track(BossPatternHazard.FallingSpike(this, centeredSpike,
                    new Vector2(start + spacing * i, groundY + 9f + (i % 2) * 0.8f), groundY).gameObject);
        }
        if (rainPickupPrefabs != null && rainPickupPrefabs.Length > 0)
        {
            int supply = rainPickupPrefabs.Length >= 4 ? (rainCycles % 2 == 0 ? 0 : 3) : 0;
            int flower = rainPickupPrefabs.Length >= 3 ? Random.Range(1, 3) : 0;
            DropPickup(rainPickupPrefabs[supply], firstItemX);
            DropPickup(rainPickupPrefabs[flower], secondItemX);
            rainCycles++;
        }
        yield return new WaitForSeconds(1.4f);
    }

    private IEnumerator FlameBreath()
    {
        FacePlayer();
        desiredSpeed = 0f;
        Vector2 mouth = new Vector2(body.position.x + facing * 0.8f, groundY + 1.05f);
        float edgeDistance = facing > 0f ? arenaRight + 1f - mouth.x : mouth.x - (arenaLeft - 1f);
        float reach = Mathf.Max(0.5f, Mathf.Min(breathLength + (Enraged ? 1.5f : 0f), edgeDistance));
        SetPhase(Phase.Breath, "");
        if (breathFlames != null)
            Track(BossPatternHazard.Breath(this, breathFlames, mouth, facing,
                reach, breathDuration + (Enraged ? 0.4f : 0f)).gameObject);
        yield return new WaitForSeconds(breathDuration + (Enraged ? 0.4f : 0f));
    }

    private void DropPickup(GameObject prefab, float x)
    {
        if (prefab == null) return;
        GameObject pickup = Instantiate(prefab, new Vector3(x, groundY + 9f, 0f), Quaternion.identity);
        pickup.name = "Boss Falling Pickup";
        pickup.AddComponent<BossFallingPickup>().Initialize(groundY);
        Track(pickup);
    }

    private void Track(GameObject obj)
    {
        patternObjects.RemoveAll(item => item == null);
        patternObjects.Add(obj);
    }

    private void FacePlayer()
    {
        if (player != null) facing = player.transform.position.x < body.position.x ? -1f : 1f;
    }

    private void SetPhase(Phase value, string message)
    {
        phase = value;
        phaseStarted = Time.time;
        if (patternLabel != null) patternLabel.text = message;
    }

    private void SpawnProjectile(Vector2 position, Vector2 direction, float speed, bool wave)
    {
        if (projectileSprite == null) return;
        projectiles.RemoveAll(projectile => projectile == null);
        GameAudio.Play(GameSound.Shot);
        projectiles.Add(BossProjectile.Create(this, projectileSprite, position, direction, speed, wave));
    }

    public void TakeDamage(float amount)
    {
        if (IsDefeated || amount <= 0) return;
        float previousHealth = health;
        health = Mathf.Max(0, health - amount);
        if (health > 0 && !halfHealthTriggered && previousHealth > maxHealth / 2 && Enraged)
        {
            halfHealthTriggered = true;
            halfHealthPending = true;
        }
        flashUntil = Time.time + 0.15f;
        if (health > 0) return;
        StopAllCoroutines();
        SetPhase(Phase.Dead, "BOSS DEFEATED");
        desiredSpeed = 0f;
        body.linearVelocity = Vector2.zero;
        body.simulated = false;
        hitbox.enabled = false;
        ClearProjectiles();
        if (flow != null) flow.AddScore(2000);
        StartCoroutine(Defeat());
    }

    public void TakeIceHit(float duration, float factor)
    {
        TakeDamage(0.5f);
        if (IsDefeated) return;
        slowedUntil = Time.time + Mathf.Max(0f, duration);
        slowFactor = Mathf.Clamp(factor, 0.1f, 1f);
    }

    public bool TryStomp()
    {
        if (IsDefeated || phase == Phase.Charge || phase == Phase.Jump || phase == Phase.HighJump) return false;
        // 밟고 튀어 오르는 동안 남아 있는 접촉은 플레이어 피해로 처리하지 않는다.
        nextContactTime = Mathf.Max(nextContactTime, Time.time + 0.6f);
        if (Time.time >= nextStompTime)
        {
            nextStompTime = Time.time + 0.6f;
            TakeDamage(1);
        }
        return true;
    }

    public void HandlePlayerContact(PlayerMovement contactPlayer)
    {
        if (IsDefeated || contactPlayer == null || Time.time < nextContactTime) return;
        nextContactTime = Time.time + 1f;
        PlayerPowerUp power = contactPlayer.GetComponent<PlayerPowerUp>();
        if (power != null && power.HandleEnemyContact(transform.position)) return;
        PlayerRespawn playerRespawn = contactPlayer.GetComponent<PlayerRespawn>();
        if (playerRespawn != null) playerRespawn.Respawn();
    }

    private IEnumerator Defeat()
    {
        float elapsed = 0f;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            transform.localScale = normalScale * Mathf.Lerp(1f, 0.15f, elapsed);
            visual.color = new Color(1f, 1f, 1f, 1f - elapsed);
            yield return null;
        }
        if (hud != null) hud.SetActive(false);
        if (flow != null) flow.CompleteLevel();
        gameObject.SetActive(false);
    }

    private void ResetBattle()
    {
        if (IsDefeated) return;
        StopAllCoroutines();
        ClearProjectiles();
        health = maxHealth;
        rainCycles = 0;
        halfHealthTriggered = false;
        halfHealthPending = false;
        slamFalling = false;
        slowedUntil = 0f;
        flashUntil = 0f;
        desiredSpeed = 0f;
        nextContactTime = Time.time + 2f;
        nextStompTime = 0f;
        body.position = home;
        body.linearVelocity = Vector2.zero;
        StartCoroutine(Battle());
    }

    private void ClearProjectiles()
    {
        foreach (BossProjectile projectile in projectiles)
            if (projectile != null) Destroy(projectile.gameObject);
        projectiles.Clear();
        foreach (GameObject obj in patternObjects)
        {
            if (obj == null) continue;
            BossPatternHazard hazard = obj.GetComponent<BossPatternHazard>();
            if (hazard != null) hazard.Expire();
            else Destroy(obj);
        }
        patternObjects.Clear();
    }

    private static Sprite[] CropFrames(Sprite strip, float[] offsets, float[] widths, Vector2 pivot)
    {
        var result = new Sprite[offsets.Length];
        for (int i = 0; i < result.Length; i++)
            result[i] = Sprite.Create(strip.texture, new Rect(strip.rect.x + offsets[i], strip.rect.y, widths[i], strip.rect.height), pivot, 50f, 0, SpriteMeshType.FullRect);
        return result;
    }

    private static Sprite[] Slice(Sprite strip, int count)
    {
        if (strip == null) return new Sprite[0];
        Sprite[] result = new Sprite[count];
        Rect rect = strip.rect;
        float width = rect.width / count;
        for (int i = 0; i < count; i++)
            result[i] = Sprite.Create(strip.texture,
                new Rect(rect.x + width * i, rect.y, width, rect.height),
                new Vector2(0.5f, 0.08f), 50f, 0, SpriteMeshType.FullRect);
        return result;
    }

    private void CreateHud()
    {
        // Keep the boss bar on the gameplay HUD canvas, below the stage heading.
        StageHud stageHud = FindAnyObjectByType<StageHud>();
        Canvas canvas = stageHud != null ? stageHud.GetComponentInParent<Canvas>() : FindAnyObjectByType<Canvas>();
        if (canvas == null) return;
        hud = new GameObject("Boss Health", typeof(RectTransform));
        hud.transform.SetParent(canvas.transform, false);
        RectTransform rect = hud.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, stageHud != null ? -90f : -76f);
        rect.sizeDelta = new Vector2(380f, 80f);
        Image border = MakeImage("Border", hud.transform, new Color(0.08f, 0.08f, 0.12f));
        border.rectTransform.anchorMin = new Vector2(0f, 0.38f);
        border.rectTransform.anchorMax = new Vector2(1f, 0.76f);
        healthFill = MakeImage("Health", border.transform, Color.red);
        healthFill.rectTransform.offsetMin = new Vector2(4f, 4f);
        healthFill.rectTransform.offsetMax = new Vector2(-4f, -4f);
        hudSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        healthFill.sprite = hudSprite;
        healthFill.type = Image.Type.Filled;
        healthFill.fillMethod = Image.FillMethod.Horizontal;
        healthLabel = MakeText("Health Label", hud.transform, 18);
        healthLabel.rectTransform.anchorMin = new Vector2(0f, 0.76f);
        healthLabel.rectTransform.anchorMax = Vector2.one;
        patternLabel = MakeText("Pattern", hud.transform, 16);
        patternLabel.rectTransform.anchorMax = new Vector2(1f, 0.36f);
    }

    private static Image MakeImage(string name, Transform parent, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        Image image = obj.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
        return image;
    }

    private static TMP_Text MakeText(string name, Transform parent, int size)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        TMP_Text text = obj.GetComponent<TMP_Text>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        text.overflowMode = TextOverflowModes.Overflow;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = text.rectTransform.offsetMax = Vector2.zero;
        text.outlineColor = Color.black;
        text.outlineWidth = 0.15f;
        return text;
    }

    private void OnDestroy()
    {
        if (respawn != null) respawn.Respawned -= ResetBattle;
        if (hud != null) Destroy(hud);
        if (hudSprite != null) Destroy(hudSprite);
        foreach (Sprite[] clip in new[] { breathPoses, breathFlames, slamFrames })
            if (clip != null) foreach (Sprite frame in clip) if (frame != null) Destroy(frame);
        if (centeredSpike != null) Destroy(centeredSpike);
        if (frames == null) return;
        foreach (Sprite[] clip in frames)
            foreach (Sprite frame in clip) if (frame != null) Destroy(frame);
    }
}









