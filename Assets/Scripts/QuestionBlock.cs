// Developed with AI assistance (OpenAI Codex).
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class QuestionBlock : MonoBehaviour
{
    [SerializeField] private GameObject[] possibleItems;
    [SerializeField] private float popUpSpeed = 4f;
    [SerializeField] private float popDuration = 0.3f;
    [SerializeField] private float hitTolerance = 0.12f;

    private BoxCollider2D blockCollider;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float playerHeadBeforePhysics;
    private float playerVerticalSpeedBeforePhysics;
    private bool used;

    private void Awake()
    {
        blockCollider = GetComponent<BoxCollider2D>();

        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer >= 0)
        {
            gameObject.layer = groundLayer;
        }
        else
        {
            Debug.LogWarning("'Ground' 레이어가 없어 물음표 박스가 바닥으로 인식되지 않을 수 있습니다.", this);
        }
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void FixedUpdate()
    {
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player == null)
        {
            return;
        }

        Collider2D playerCollider = player.GetComponent<Collider2D>();
        Rigidbody2D playerBody = player.GetComponent<Rigidbody2D>();
        if (playerCollider != null && playerBody != null)
        {
            playerHeadBeforePhysics = playerCollider.bounds.max.y;
            playerVerticalSpeedBeforePhysics = playerBody.linearVelocity.y;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (used || collision.collider.GetComponentInParent<PlayerMovement>() == null)
        {
            return;
        }

        float blockBottom = blockCollider.bounds.min.y;
        bool headWasUnderBlock = playerHeadBeforePhysics <= blockBottom + hitTolerance &&
                                 playerHeadBeforePhysics >= blockBottom - 0.3f;
        bool playerWasMovingUp = playerVerticalSpeedBeforePhysics > 0.05f;
        bool touchedUnderside = false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).point.y <= blockBottom + hitTolerance)
            {
                touchedUnderside = true;
                break;
            }
        }

        if (headWasUnderBlock && playerWasMovingUp && touchedUnderside)
        {
            ReleaseItem();
        }
    }

    private void ReleaseItem()
    {
        if (possibleItems == null || possibleItems.Length == 0)
        {
            Debug.LogWarning($"{name}: Possible Items에 아이템 프리팹을 넣어 주세요.", this);
            return;
        }

        GameObject[] validItems = System.Array.FindAll(possibleItems, item => item != null);
        if (validItems.Length == 0)
        {
            Debug.LogWarning($"{name}: Possible Items에 아이템 프리팹을 넣어 주세요.", this);
            return;
        }

        used = true;


        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor * 0.55f;
        }

        GameObject itemPrefab = validItems[Random.Range(0, validItems.Length)];
        Bounds bounds = blockCollider.bounds;
        Vector3 spawnPosition = new Vector3(
            bounds.center.x,
            bounds.max.y + 0.25f,
            transform.position.z
        );
        GameObject item = Instantiate(itemPrefab, spawnPosition, Quaternion.identity);

        Rigidbody2D itemBody = item.GetComponent<Rigidbody2D>();
        if (itemBody == null)
        {
            itemBody = item.AddComponent<Rigidbody2D>();
        }

        itemBody.bodyType = RigidbodyType2D.Dynamic;
        itemBody.gravityScale = 0f;
        itemBody.constraints = RigidbodyConstraints2D.FreezeRotation;
        itemBody.linearVelocity = Vector2.up * popUpSpeed;
        StartCoroutine(StopPop(itemBody));
    }

    private IEnumerator StopPop(Rigidbody2D itemBody)
    {
        yield return new WaitForSeconds(popDuration);
        if (itemBody != null)
        {
            itemBody.linearVelocity = Vector2.zero;
            itemBody.bodyType = RigidbodyType2D.Kinematic;
        }
    }
}