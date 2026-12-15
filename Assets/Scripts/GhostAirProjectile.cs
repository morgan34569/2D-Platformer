// Developed with AI assistance (OpenAI Codex).
using UnityEngine;

public class GhostAirProjectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 4f;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction, float speed)
    {
        rb.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player == null)
        {
            return;
        }

        PlayerPowerUp powerUp = player.GetComponent<PlayerPowerUp>();
        bool protectedByPowerUp = powerUp != null && powerUp.HandleEnemyContact(transform.position);
        if (!protectedByPowerUp)
        {
            PlayerRespawn respawn = player.GetComponent<PlayerRespawn>();
            if (respawn != null)
            {
                respawn.Respawn();
            }
        }

        Destroy(gameObject);
    }
}
