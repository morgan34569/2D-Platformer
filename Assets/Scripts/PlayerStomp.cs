using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerStomp : MonoBehaviour
{
    [SerializeField] private float stompBounce = 7f;
    [SerializeField] private float topContactTolerance = 0.12f;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private PlayerRespawn playerRespawn;
    private PlayerPowerUp playerPowerUp;
    private float bottomBeforePhysics;
    private float verticalVelocityBeforePhysics;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        playerRespawn = GetComponent<PlayerRespawn>();
        playerPowerUp = GetComponent<PlayerPowerUp>();
        bottomBeforePhysics = playerCollider.bounds.min.y;
    }

    private void FixedUpdate()
    {
        bottomBeforePhysics = playerCollider.bounds.min.y;
        verticalVelocityBeforePhysics = rb.linearVelocity.y;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleEnemyCollision(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        HandleEnemyCollision(collision);
    }

    private void HandleEnemyCollision(Collision2D collision)
    {
        EnemyHealth enemy = collision.collider.GetComponentInParent<EnemyHealth>();
        BossController boss = collision.collider.GetComponentInParent<BossController>();
        if (enemy == null && boss == null) return;

        Collider2D enemyCollider = collision.collider;
        float enemyTop = enemyCollider.bounds.max.y;
        bool wasAboveEnemy = bottomBeforePhysics >= enemyTop - topContactTolerance;
        bool wasFalling = verticalVelocityBeforePhysics < -0.15f;
        bool contactOnTop = false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);
            if (contact.point.y >= enemyTop - topContactTolerance)
            {
                contactOnTop = true;
                break;
            }
        }


        if (wasAboveEnemy && wasFalling && contactOnTop)
        {
            if (boss != null && !boss.TryStomp())
            {
                boss.HandlePlayerContact(GetComponent<PlayerMovement>());
                return;
            }
            if (enemy != null && boss == null) enemy.Die();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompBounce);
            return;
        }

        if (boss != null)
        {
            boss.HandlePlayerContact(GetComponent<PlayerMovement>());
            return;
        }

        if (playerPowerUp != null && playerPowerUp.HandleEnemyContact(enemy.transform.position))
        {
            return;
        }

        if (playerRespawn != null)
        {
            playerRespawn.Respawn();
        }
    }
}




