using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
[RequireComponent(typeof(Rigidbody2D))]
public class GhostAI : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float leashRadius = 8f;
    [SerializeField] private float detectionRange = 30f;
    [SerializeField] private float stopDistance = 4f;
    [SerializeField] private GameObject airProjectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float attackRange = 30f;
    [SerializeField] private float projectileSpeed = 6f;
    [SerializeField] private float attackCooldown = 2.5f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float nextAttackTime;
    private Vector2 homePosition;
    private EnemyHealth health;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = GetComponent<EnemyHealth>();
        homePosition = rb.position;
        rb.gravityScale = 0f;
        rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
    }

    private void Start()
    {
        if (target == null) FindPlayer();
    }

    private bool pursuing;
    private bool approaching;

    private void FixedUpdate()
    {
        if (target == null) FindPlayer();
        if (target == null) { rb.linearVelocity = Vector2.zero; return; }
        Vector2 toPlayer = (Vector2)target.position - rb.position;
        float distance = toPlayer.magnitude;
        // Separate enter/exit distances prevent rapid state changes at the boundary.
        if (!pursuing && distance <= detectionRange) pursuing = true;
        else if (pursuing && distance > detectionRange + 0.75f) pursuing = false;

        if (!pursuing)
        {
            approaching = false;
            MoveTo(homePosition);
            return;
        }
        if (spriteRenderer != null && Mathf.Abs(toPlayer.x) > 0.2f)
            spriteRenderer.flipX = toPlayer.x < 0;
        if (distance <= attackRange && Time.time >= nextAttackTime) FireAtPlayer(toPlayer);

        if (distance > stopDistance + 0.25f) approaching = true;
        else if (distance <= stopDistance) approaching = false;
        Vector2 goal = rb.position;
        if (approaching)
            goal = (Vector2)target.position - toPlayer.normalized * stopDistance;
        // Clamp the destination, rather than repeatedly reversing at the leash edge.
        goal = homePosition + Vector2.ClampMagnitude(goal - homePosition, Mathf.Max(0.1f, leashRadius));
        MoveTo(goal);
    }

    private void MoveTo(Vector2 destination)
    {
        Vector2 delta = destination - rb.position;
        if (delta.sqrMagnitude < 0.0025f) { rb.linearVelocity = Vector2.zero; return; }
        float speed = moveSpeed * (health != null ? health.SpeedMultiplier : 1f);
        rb.linearVelocity = Vector2.ClampMagnitude(delta / Time.fixedDeltaTime, speed);
    }

    private void FindPlayer()
    {
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            target = player.transform;
        }
    }

    private void FireAtPlayer(Vector2 direction)
    {
        if (airProjectilePrefab == null)
        {
            return;
        }

        nextAttackTime = Time.time + Mathf.Max(0.1f, attackCooldown);
        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
        GameObject projectileObject = Instantiate(airProjectilePrefab, spawnPosition, Quaternion.identity);
        GhostAirProjectile projectile = projectileObject.GetComponent<GhostAirProjectile>();
        if (projectile != null)
        {
            projectile.Launch(direction, projectileSpeed);
            nextAttackTime = Time.time + attackCooldown;
        }
        else
        {
            Destroy(projectileObject);
        }
    }
}