// Developed with AI assistance (OpenAI Codex).
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class BossProjectile : MonoBehaviour
{
    private BossController owner;
    private Rigidbody2D body;
    private bool wave;
    private bool spent;

    public static BossProjectile Create(BossController owner, Sprite sprite, Vector2 position,
                                        Vector2 direction, float speed, bool wave)
    {
        GameObject obj = new GameObject(wave ? "Boss Shockwave" : "Boss Fireball");
        obj.transform.position = position;
        int layer = LayerMask.NameToLayer("Projectile");
        if (layer >= 0) obj.layer = layer;
        SpriteRenderer visual = obj.AddComponent<SpriteRenderer>();
        visual.sprite = sprite;
        visual.sortingOrder = 12;
        visual.color = wave ? new Color(1f, 0.75f, 0.15f) : new Color(1f, 0.4f, 0.15f);
        visual.flipX = direction.x > 0f;
        float size = wave ? 0.6f : 0.55f;
        float spriteWidth = Mathf.Max(sprite.bounds.size.x, 0.01f);
        obj.transform.localScale = Vector3.one * (size / spriteWidth);
        Rigidbody2D body = obj.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        CircleCollider2D collider = obj.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = spriteWidth * 0.35f;
        BossProjectile projectile = obj.AddComponent<BossProjectile>();
        projectile.owner = owner;
        projectile.body = body;
        projectile.wave = wave;
        body.linearVelocity = direction.normalized * speed;
        Destroy(obj, 5f);
        return projectile;
    }

    private void Update()
    {
        if (owner == null || owner.IsDefeated)
        {
            Destroy(gameObject);
            return;
        }
        if (wave) transform.Rotate(0f, 0f, -body.linearVelocity.x * 60f * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (spent) return;
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player == null) return;
        spent = true;
        if (owner != null) owner.HandlePlayerContact(player);
        Destroy(gameObject);
    }
}
