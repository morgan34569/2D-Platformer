using UnityEngine;
using System.Collections;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float deathAnimationDuration = 0.32f;
    [SerializeField, Range(0.1f, 0.9f)] private float squashHeight = 0.5f;

    [SerializeField] private int maxHealth = 2;
    [SerializeField] private Color iceTint = new Color(0.35f, 0.7f, 1f, 1f);

    private bool isDying;
    private int health;
    private float slowedUntil;
    private float speedMultiplier = 1f;
    private SpriteRenderer[] spriteRenderers;
    private Color[] originalColors;

    public float SpeedMultiplier => Time.time < slowedUntil ? speedMultiplier : 1f;

    private void Awake()
    {
        health = Mathf.Max(1, maxHealth);
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalColors[i] = spriteRenderers[i].color;
        }
    }

    private void Update()
    {
        if (slowedUntil <= 0f || Time.time < slowedUntil || isDying) return;
        slowedUntil = 0f;
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null) spriteRenderers[i].color = originalColors[i];
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDying || amount <= 0) return;
        health -= amount;
        if (health <= 0) Die();
    }

    public void TakeIceHit(float slowDuration, float slowFactor)
    {
        TakeDamage(1);
        if (isDying) return;

        slowedUntil = Time.time + Mathf.Max(0f, slowDuration);
        speedMultiplier = Mathf.Clamp(slowFactor, 0.1f, 1f);
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null) spriteRenderers[i].color = iceTint;
        }
    }

    public void Die()
    {
        if (isDying) return;

        isDying = true;

        // 코인(100점)의 두 배를 적 처치 보상으로 지급한다.
        GameFlowManager gameFlow = FindAnyObjectByType<GameFlowManager>();
        if (gameFlow != null) gameFlow.AddScore(200);

        // 죽는 동안 이동하거나 플레이어와 다시 충돌하지 않게 한다.
        foreach (Collider2D enemyCollider in GetComponentsInChildren<Collider2D>())
        {
            enemyCollider.enabled = false;
        }

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.simulated = false;
        }

        EnemyPatrol patrol = GetComponent<EnemyPatrol>();
        if (patrol != null) patrol.enabled = false;

        BeeDiveAI bee = GetComponent<BeeDiveAI>();
        if (bee != null) bee.enabled = false;

        GhostAI ghost = GetComponent<GhostAI>();
        if (ghost != null) ghost.enabled = false;

        StartCoroutine(PlayDeathAnimation());
    }

    private IEnumerator PlayDeathAnimation()
    {
        Vector3 initialScale = transform.localScale;
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
        Color[] initialColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            initialColors[i] = renderers[i].color;
        }

        float duration = Mathf.Max(0.05f, deathAnimationDuration);
        float squashDuration = duration * 0.38f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            if (elapsed < squashDuration)
            {
                float squashProgress = Mathf.Clamp01(elapsed / squashDuration);
                transform.localScale = new Vector3(
                    initialScale.x * Mathf.Lerp(1f, 1.12f, squashProgress),
                    initialScale.y * Mathf.Lerp(1f, squashHeight, squashProgress),
                    initialScale.z
                );
            }
            else
            {
                float shrinkProgress = Mathf.InverseLerp(squashDuration, duration, elapsed);
                transform.localScale = Vector3.Lerp(
                    new Vector3(initialScale.x * 1.12f, initialScale.y * squashHeight, initialScale.z),
                    Vector3.zero,
                    shrinkProgress
                );

                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] == null) continue;
                    Color color = initialColors[i];
                    color.a *= 1f - shrinkProgress;
                    renderers[i].color = color;
                }
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}
