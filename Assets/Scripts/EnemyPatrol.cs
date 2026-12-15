using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float edgeCheckDistance = 0.25f;
    [SerializeField] private float edgeCheckForwardOffset = 0.05f;

    [SerializeField, Min(0.25f)] private float patrolHalfWidth = 2.5f;
    [SerializeField] private bool ignoreVerticalPlatforms;
    private float patrolCenterX;

    private readonly Collider2D[] hazardHits = new Collider2D[16];
    private ContactFilter2D hazardFilter;
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    private int direction = 1;
    private EnemyHealth health;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        patrolCenterX = rb.position.x;
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = GetComponent<EnemyHealth>();
        hazardFilter = new ContactFilter2D { useTriggers = true, useLayerMask = false };
    }

    private void Start()
    {
        if (!ignoreVerticalPlatforms) return;
        // Only this enemy ignores elevators. Player/platform collisions are unchanged.
        foreach (var platform in FindObjectsByType<MovingPlatform>(FindObjectsSortMode.None))
        {
            if (!platform.IsVertical) continue;
            foreach (var surface in platform.GetComponentsInChildren<Collider2D>())
                Physics2D.IgnoreCollision(boxCollider, surface);
        }
    }

    private bool IgnoreSurface(Collider2D surface)
    {
        if (!ignoreVerticalPlatforms || surface == null) return false;
        var moving = surface.GetComponentInParent<MovingPlatform>();
        return moving != null && moving.IsVertical;
    }

    // Trigger 가시도 감지하되, 발 아래나 다른 층의 가시는 순찰을 방해하지 않는다.
    private bool HazardAhead(Bounds bounds)
    {
        float lookAhead = 0.25f + Mathf.Abs(moveSpeed) * Time.fixedDeltaTime;
        float height = Mathf.Min(0.6f, bounds.size.y * 0.75f);
        Vector2 center = new Vector2(
            bounds.center.x + direction * (bounds.extents.x + lookAhead * 0.5f),
            bounds.min.y + 0.03f + height * 0.5f);
        int count = Physics2D.OverlapBox(center, new Vector2(lookAhead, height),
            0f, hazardFilter, hazardHits);
        for (int i = 0; i < count; i++)
        {
            Collider2D hit = hazardHits[i];
            if (hit == null || hit == boxCollider) continue;
            if (hit.CompareTag("Hazard") ||
                (hit.attachedRigidbody != null && hit.attachedRigidbody.CompareTag("Hazard")))
                return true;
        }
        return false;
    }
    private ContactFilter2D groundFilter;
    private readonly RaycastHit2D[] terrainHits = new RaycastHit2D[16];
    private float nextTurnTime;

    private bool GroundBelow(Vector2 origin, float distance)
    {
        int count = Physics2D.Raycast(origin, Vector2.down, groundFilter, terrainHits, distance);
        for (int i = 0; i < count; i++)
            if (terrainHits[i].collider != boxCollider && !IgnoreSurface(terrainHits[i].collider) && terrainHits[i].normal.y > 0.25f) return true;
        return false;
    }

    private bool CanWalk(Bounds bounds, int heading)
    {
        Vector2 foot = new Vector2(bounds.center.x + heading *
            (bounds.extents.x + edgeCheckForwardOffset + moveSpeed * Time.fixedDeltaTime), bounds.min.y + 0.08f);
        if (!GroundBelow(foot, Mathf.Max(0.16f, edgeCheckDistance))) return false;
        int count = Physics2D.BoxCast(bounds.center, new Vector2(bounds.size.x * 0.85f, bounds.size.y * 0.65f),
            0, Vector2.right * heading, groundFilter, terrainHits, 0.1f + moveSpeed * Time.fixedDeltaTime);
        for (int i = 0; i < count; i++)
        {
            var hit = terrainHits[i];
            if (hit.collider == boxCollider || hit.rigidbody == rb || IgnoreSurface(hit.collider)) continue;
            if (Vector2.Dot(hit.normal, Vector2.left * heading) > 0.7f) return false;
        }
        return !HazardAhead(bounds);
    }

    private void FixedUpdate()
    {
        groundFilter = new ContactFilter2D();
        groundFilter.SetLayerMask(groundLayer); groundFilter.useTriggers = false;
        Bounds bounds = boxCollider.bounds;
        bool grounded = GroundBelow(new Vector2(bounds.center.x, bounds.min.y + 0.08f), Mathf.Max(0.18f, edgeCheckDistance));
        bool canMove = false;
        // Falling or spawning above the floor must not flip the facing every frame.
        if (grounded)
        {
            float limit = Mathf.Max(0.25f, patrolHalfWidth);
            if (direction > 0 && rb.position.x >= patrolCenterX + limit - moveSpeed * Time.fixedDeltaTime ||
                direction < 0 && rb.position.x <= patrolCenterX - limit + moveSpeed * Time.fixedDeltaTime)
            {
                direction = -direction;
                nextTurnTime = Time.fixedTime + 0.15f;
            }
            canMove = CanWalk(bounds, direction);
            if (!canMove && Time.fixedTime >= nextTurnTime)
            {
                int oldDirection = direction;
                direction = -direction;
                if (CanWalk(bounds, direction))
                { canMove = true; nextTurnTime = Time.fixedTime + 0.15f; }
                else direction = oldDirection; // Too narrow or blocked on both sides: wait.
            }
        }
        rb.linearVelocity = new Vector2(canMove ? direction * moveSpeed *
            (health != null ? health.SpeedMultiplier : 1f) : 0f, rb.linearVelocity.y);
        if (spriteRenderer != null) spriteRenderer.flipX = direction < 0;
    }
}
