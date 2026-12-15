using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private string hazardTag = "Hazard";
    [SerializeField] private float fallDeathY = -12f;

    public event System.Action Respawned;

    private Rigidbody2D rb;
    private Vector2 respawnPosition;
    private PlayerMovement playerMovement;
    private PlayerPowerUp playerPowerUp;
    private bool isRespawning;
    private float nextRespawnTime;
    private float effectiveFallDeathY;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
        playerPowerUp = GetComponent<PlayerPowerUp>();
        respawnPosition = rb.position;
        // 스테이지를 아래로 옮겨도 시작 지점에서 바로 낙사하지 않도록 한다.
        effectiveFallDeathY = Mathf.Min(fallDeathY, respawnPosition.y - 12f);
    }

    private void Update()
    {
        if (rb.position.y < effectiveFallDeathY)
        {
            Respawn();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(hazardTag))
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        if (isRespawning || Time.time < nextRespawnTime) return;
        isRespawning = true;

        GameFlowManager gameFlow = FindAnyObjectByType<GameFlowManager>();
        // 목숨이 없거나 게임이 끝났다면 부활하지 않고 관리자의 초기화를 기다린다.
        bool canRespawn = gameFlow == null || gameFlow.TryLoseLife();
        // Losing a life always clears every item form, even on the final life.
        if (playerPowerUp != null) playerPowerUp.ResetForRespawn();
        if (!canRespawn) return;

        // 같은 순간 여러 적/가시에 닿아도 한 번만 차감한다.
        nextRespawnTime = Time.time + 0.5f;

        rb.position = respawnPosition;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        if (playerMovement != null)
        {
            playerMovement.ResetJumpState();
        }

        FallingPlatform.ResetAllPlatforms();
        Respawned?.Invoke();
        isRespawning = false;
    }

    public void SetCheckpoint(Vector2 checkpointPosition)
    {
        respawnPosition = checkpointPosition;
        effectiveFallDeathY = Mathf.Min(effectiveFallDeathY, respawnPosition.y - 12f);
    }
}




