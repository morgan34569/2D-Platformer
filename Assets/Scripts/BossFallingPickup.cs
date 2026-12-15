// Developed with AI assistance (OpenAI Codex).
using UnityEngine;

// Existing pickup prefabs retain their collection behaviour while falling onto the arena.
public class BossFallingPickup : MonoBehaviour
{
    private float floorY;
    private float speed;
    private float centerOffset;
    private Rigidbody2D body;

    public void Initialize(float groundY)
    {
        SpriteRenderer visual = GetComponentInChildren<SpriteRenderer>();
        centerOffset = visual != null ? Mathf.Max(0.2f, visual.bounds.extents.y) : 0.35f;
        floorY = groundY + centerOffset;
        body = GetComponent<Rigidbody2D>();
        if (body == null) body = gameObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.linearVelocity = Vector2.zero;
        Destroy(gameObject, 22f);
    }

    private void FixedUpdate()
    {
        if (body == null || body.position.y <= floorY) return;
        speed += 12f * Time.fixedDeltaTime;
        Vector2 next = body.position + Vector2.down * speed * Time.fixedDeltaTime;
        next.y = Mathf.Max(floorY, next.y);
        body.MovePosition(next);
    }
}
