// Developed with AI assistance (OpenAI Codex).
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class IceProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private float slowDuration = 4f;
    [SerializeField, Range(0.1f, 1f)] private float slowFactor = 0.5f;

    private bool hasHit;
    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        body.gravityScale = 0f;
    }

    public void Launch(float direction)
    {
        direction = direction < 0f ? -1f : 1f;
        body.linearVelocity = Vector2.right * direction * speed;
        if (spriteRenderer != null) spriteRenderer.flipX = direction > 0f;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit || other.gameObject.layer == LayerMask.NameToLayer("Projectile")) return;

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        BossController boss = other.GetComponentInParent<BossController>();
        if (enemy == null && boss == null) return;
        hasHit = true;

        if (boss != null) boss.TakeIceHit(slowDuration, slowFactor);
        else enemy.TakeIceHit(slowDuration, slowFactor);
        Destroy(gameObject);
    }
}
