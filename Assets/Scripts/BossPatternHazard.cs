// Developed with AI assistance (OpenAI Codex).
using UnityEngine;

// Boss-owned hazards are removed when the fight resets or the boss is defeated.
public class BossPatternHazard : MonoBehaviour
{
    private enum Kind { Warning, FallingSpike, Breath }
    private Kind kind;
    private BossController owner;
    private Rigidbody2D body;
    private BoxCollider2D breathCollider;
    private SpriteRenderer[] flames;
    private Material lineMaterial;
    private float groundY;
    private float elapsed;
    private float duration;
    private float downwardSpeed;
    private float landedAt = -1f;
    private float length;
    private float direction;
    private Sprite[] breathFrames;
    private bool expired;

    public static BossPatternHazard Warning(BossController owner, Vector2 from, Vector2 to,
                                             Color color, float duration)
    {
        GameObject obj = new GameObject("Boss Attack Warning");
        BossPatternHazard hazard = obj.AddComponent<BossPatternHazard>();
        hazard.owner = owner;
        hazard.kind = Kind.Warning;
        hazard.duration = duration;
        LineRenderer line = obj.AddComponent<LineRenderer>();
        hazard.lineMaterial = new Material(Shader.Find("Sprites/Default"));
        line.sharedMaterial = hazard.lineMaterial;
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.SetPosition(0, from);
        line.SetPosition(1, to);
        line.startWidth = line.endWidth = 0.14f;
        line.startColor = line.endColor = color;
        line.sortingOrder = 13;
        return hazard;
    }

    public static BossPatternHazard FallingSpike(BossController owner, Sprite sprite, Vector2 position, float groundY)
    {
        GameObject obj = MakeTriggerObject("Boss Falling Spike", position);
        BossPatternHazard hazard = obj.AddComponent<BossPatternHazard>();
        hazard.owner = owner;
        hazard.kind = Kind.FallingSpike;
        hazard.groundY = groundY;
        hazard.duration = 8f;
        SpriteRenderer visual = obj.AddComponent<SpriteRenderer>();
        visual.sprite = sprite;
        visual.sortingOrder = 12;
        float width = Mathf.Max(sprite.bounds.size.x, 0.01f);
        obj.transform.localScale = Vector3.one * (0.9f / width);
        CircleCollider2D collider = obj.AddComponent<CircleCollider2D>();
        collider.radius = width * 0.36f;
        collider.isTrigger = true;
        hazard.body = obj.GetComponent<Rigidbody2D>();
        return hazard;
    }

    public static BossPatternHazard Breath(BossController owner, Sprite[] sprites, Vector2 mouth,
                                           float direction, float length, float duration)
    {
        GameObject obj = MakeTriggerObject("Boss Flame Breath", mouth);
        BossPatternHazard hazard = obj.AddComponent<BossPatternHazard>();
        hazard.owner = owner;
        hazard.kind = Kind.Breath;
        hazard.breathFrames = sprites;
        hazard.direction = direction;
        hazard.length = length;
        hazard.duration = duration;
        hazard.breathCollider = obj.AddComponent<BoxCollider2D>();
        hazard.breathCollider.isTrigger = true;
        hazard.breathCollider.enabled = false;
        int count = 1;
        hazard.flames = new SpriteRenderer[count];
        for (int i = 0; i < count; i++)
        {
            GameObject flame = new GameObject("Flame");
            flame.transform.SetParent(obj.transform, false);
            SpriteRenderer renderer = flame.AddComponent<SpriteRenderer>();
            renderer.sprite = sprites[0];
            renderer.flipX = direction < 0f;
            renderer.sortingOrder = 12;
            hazard.flames[i] = renderer;
        }
        hazard.UpdateBreath();
        return hazard;
    }

    private static GameObject MakeTriggerObject(string name, Vector2 position)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        int layer = LayerMask.NameToLayer("Projectile");
        if (layer >= 0) obj.layer = layer;
        Rigidbody2D body = obj.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        return obj;
    }

    private void Update()
    {
        if (expired || owner == null || owner.IsDefeated)
        {
            Expire();
            return;
        }
        elapsed += Time.deltaTime;
        if (kind == Kind.Breath) UpdateBreath();
        if (elapsed >= duration) Expire();
    }

    private void FixedUpdate()
    {
        if (kind != Kind.FallingSpike || body == null || expired) return;
        if (landedAt >= 0f)
        {
            if (Time.time - landedAt > 2.5f) Expire();
            return;
        }
        downwardSpeed += 17f * Time.fixedDeltaTime;
        Vector2 next = body.position + Vector2.down * downwardSpeed * Time.fixedDeltaTime;
        float surface = groundY + 0.42f;
        if (next.y <= surface)
        {
            next.y = surface;
            landedAt = Time.time;
        }
        body.MovePosition(next);
        transform.Rotate(0f, 0f, 180f * Time.fixedDeltaTime);
    }

    private void UpdateBreath()
    {
        if (flames == null) return;
        float growth = Mathf.Min(Mathf.Clamp01(elapsed / 0.35f),
                                 Mathf.Clamp01((duration - elapsed) / 0.25f));
        float activeLength = length * growth;
        breathCollider.enabled = activeLength > 0.2f;
        breathCollider.size = new Vector2(Mathf.Max(0.05f, activeLength - 0.15f), 0.75f);
        breathCollider.offset = new Vector2(direction * activeLength * 0.5f, 0f);
        SpriteRenderer flame = flames[0];
        // Use the continuous mouth-to-tip flame; detached tip images create visible cuts.
        flame.sprite = breathFrames[0];
        flame.enabled = activeLength > 0.05f;
        flame.transform.localScale = new Vector3((activeLength + 0.18f) / Mathf.Max(0.01f, flame.sprite.bounds.size.x),
            (1.4f + 0.06f * Mathf.Sin(elapsed * 25f)) / flame.sprite.bounds.size.y, 1f);
        flame.transform.localPosition = new Vector3(direction * (activeLength * 0.5f - 0.09f), 0f, 0f);
        flame.color = Color.white;
    }

    private void OnTriggerEnter2D(Collider2D other) { HitPlayer(other); }
    private void OnTriggerStay2D(Collider2D other) { HitPlayer(other); }

    private void HitPlayer(Collider2D other)
    {
        if (expired || kind == Kind.Warning || owner == null || owner.IsDefeated) return;
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player != null) owner.HandlePlayerContact(player);
    }

    public void Expire()
    {
        if (expired) return;
        expired = true;
        foreach (Collider2D collider in GetComponents<Collider2D>()) collider.enabled = false;
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (lineMaterial != null) Destroy(lineMaterial);
    }
}


