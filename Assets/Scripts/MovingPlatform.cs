// Developed with AI assistance (OpenAI Codex).
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class MovingPlatform : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float horizontalRange = 1.3f;
    [SerializeField, Min(0.1f)] private float moveSpeed = 1.1f;

    [SerializeField] private bool verticalMotion;
    private readonly RaycastHit2D[] crushHits = new RaycastHit2D[16];
    private Rigidbody2D rb;
    private Vector2 startingPosition;
    private float distanceTravelled;

    public bool IsVertical => verticalMotion;

    public Vector2 SurfaceVelocity { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startingPosition = rb.position;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void FixedUpdate()
    {
        // A falling ice platform keeps its own fall behavior after it is touched.
        if (rb.bodyType != RigidbodyType2D.Kinematic)
        {
            SurfaceVelocity = Vector2.zero;
            return;
        }

        distanceTravelled += moveSpeed * Time.fixedDeltaTime;
        float offset = Mathf.PingPong(distanceTravelled + horizontalRange, horizontalRange * 2f)
                       - horizontalRange;
        Vector2 nextPosition = startingPosition + (verticalMotion ? Vector2.up : Vector2.right) * offset;
        SurfaceVelocity = (nextPosition - rb.position) / Time.fixedDeltaTime;
        rb.MovePosition(nextPosition);
    }


    private void OnCollisionEnter2D(Collision2D collision) { CheckCrushing(collision); }
    private void OnCollisionStay2D(Collision2D collision) { CheckCrushing(collision); }

    private void CheckCrushing(Collision2D collision)
    {
        if (!verticalMotion || Mathf.Abs(SurfaceVelocity.y) < 0.01f) return;
        var player = collision.gameObject.GetComponentInParent<PlayerRespawn>();
        if (player == null) return;
        var playerCollider = collision.collider;
        float direction = Mathf.Sign(SurfaceVelocity.y);
        Bounds bounds = playerCollider.bounds;
        bool pushing = false;
        foreach (var contact in collision.contacts)
        {
            // Only a platform pressing the feet upwards or the head downwards can crush.
            if (direction > 0 && contact.point.y <= bounds.min.y + 0.12f ||
                direction < 0 && contact.point.y >= bounds.max.y - 0.12f)
            { pushing = true; break; }
        }
        if (!pushing) return;

        var filter = new ContactFilter2D();
        filter.useTriggers = false;
        filter.SetLayerMask(Physics2D.GetLayerCollisionMask(playerCollider.gameObject.layer));
        Vector2 pushDirection = Vector2.up * direction;
        float distance = 0.04f + Mathf.Abs(SurfaceVelocity.y) * Time.fixedDeltaTime;
        int count = playerCollider.Cast(pushDirection, filter, crushHits, distance);
        for (int i = 0; i < count; i++)
        {
            var hit = crushHits[i];
            if (hit.collider == null || hit.collider.attachedRigidbody == rb ||
                hit.collider.transform.IsChildOf(player.transform)) continue;
            // Other actors and the side of a wall are not opposing terrain.
            if (hit.rigidbody != null && hit.rigidbody.bodyType == RigidbodyType2D.Dynamic) continue;
            if (Vector2.Dot(hit.normal, -pushDirection) < 0.7f) continue;
            player.Respawn(); // Existing life counter, checkpoint and duplicate-hit guard.
            return;
        }
    }

    public void ResetPath()
    {
        startingPosition = transform.position;
        distanceTravelled = 0f;
        SurfaceVelocity = Vector2.zero;
    }
}


