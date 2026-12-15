using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
[RequireComponent(typeof(Rigidbody2D))]
public class FireballProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private Sprite explosionStrip;
    [SerializeField, Min(0.05f)] private float explosionDuration = 0.42f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0f;
    }

    public void Launch(float direction)
    {
        direction = Mathf.Sign(direction);
        rb.linearVelocity = Vector2.right * direction * speed;

        if (spriteRenderer != null)
        {
            // 현재 불꽃 원본 그림은 왼쪽을 향하므로 오른쪽 발사 때 좌우 반전한다.
            spriteRenderer.flipX = direction > 0f;
        }

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        // 플레이어 불꽃은 유령 불꽃 등 Projectile 레이어의 탄환을 적으로 처리하지 않는다.
        if (other.gameObject.layer == LayerMask.NameToLayer("Projectile"))
        {
            return;
        }

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        BossController boss = other.GetComponentInParent<BossController>();
        if (enemy == null && boss == null) return;
        if (boss != null && boss.IsDefeated) return;

        hasHit = true;
        if (boss != null) boss.TakeDamage(1);
        else enemy.TakeDamage(2);

        if (explosionStrip != null)
        {
            Vector2 impactPoint = other.ClosestPoint(transform.position);
            GameObject effect = new GameObject("Fireball Impact");
            effect.transform.position = new Vector3(impactPoint.x, impactPoint.y, transform.position.z);
            effect.AddComponent<FireballExplosion>()
                .Play(explosionStrip, spriteRenderer, explosionDuration);
        }

        Destroy(gameObject);
    }
}

