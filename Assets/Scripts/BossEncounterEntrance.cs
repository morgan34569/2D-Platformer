// Developed with AI assistance (OpenAI Codex).
using UnityEngine;
[RequireComponent(typeof(Collider2D))]
public class BossEncounterEntrance : MonoBehaviour
{
    [SerializeField] private GameObject boss;
    [SerializeField] private GameObject arenaWall;
    [SerializeField] private Vector2 entryPosition;
    [SerializeField] private Vector3 cameraPosition;
    [SerializeField] private float cameraSize = 6.5f;
    private bool entered;
    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerMovement>();
        if (entered || player == null) return;
        entered = true;
        var body = player.GetComponent<Rigidbody2D>();
        body.position = entryPosition;
        body.linearVelocity = Vector2.zero;
        player.ResetJumpState();
        player.GetComponent<PlayerRespawn>().SetCheckpoint(entryPosition);
        Camera.main.GetComponent<CameraFollow>().LockView(cameraPosition, cameraSize);
        arenaWall.SetActive(true);
        boss.SetActive(true);
    }
}
