// Developed with AI assistance (OpenAI Codex).
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class FallingPlatform : MonoBehaviour
{
    [SerializeField] private float dropDelay = 0.35f;
    [SerializeField] private float fallGravity = 2.5f;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool hasBeenTouched;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        startPosition = transform.position;
        startRotation = transform.rotation;

        // 고드름 그림 전체를 충돌 상자로 쓰지 않고 윗면에만 얇은 발판을 둔다.
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null && sprite.sprite != null)
        {
            Vector2 spriteSize = sprite.drawMode == SpriteDrawMode.Simple
                ? sprite.sprite.bounds.size : sprite.size;
            const float surfaceHeight = 0.14f;
            boxCollider.size = new Vector2(spriteSize.x * 0.92f, surfaceHeight);
            boxCollider.offset = new Vector2(0f, spriteSize.y * 0.5f - surfaceHeight * 0.5f);
        }

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasBeenTouched) return;

        PlayerMovement player = collision.collider.GetComponentInParent<PlayerMovement>();
        if (player == null) return;

        Rigidbody2D playerBody = player.GetComponent<Rigidbody2D>();
        Collider2D playerCollider = collision.collider;
        float platformTop = boxCollider.bounds.max.y;
        bool fallingOntoTop = playerBody != null &&
                              (playerBody.linearVelocity.y < -0.05f || collision.relativeVelocity.y < -0.05f) &&
                              playerCollider.bounds.min.y >= platformTop - 0.12f;

        if (!fallingOntoTop) return;

        hasBeenTouched = true;
        StartCoroutine(DropAfterDelay());
    }

    private IEnumerator DropAfterDelay()
    {
        yield return new WaitForSeconds(dropDelay);
        if (rb == null) yield break;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = fallGravity;
    }

    public void ResetPlatform()
    {
        StopAllCoroutines();
        hasBeenTouched = false;
        transform.SetPositionAndRotation(startPosition, startRotation);
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        MovingPlatform movingPlatform = GetComponent<MovingPlatform>();
        if (movingPlatform != null) movingPlatform.ResetPath();
        gameObject.SetActive(true);
    }

    public static void ResetAllPlatforms()
    {
        FallingPlatform[] platforms = FindObjectsByType<FallingPlatform>(FindObjectsSortMode.None);
        foreach (FallingPlatform platform in platforms)
        {
            platform.ResetPlatform();
        }
        Physics2D.SyncTransforms();
    }
}


