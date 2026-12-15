// Developed with AI assistance (OpenAI Codex).
using UnityEngine;

// A kinematic beam pivots around its centre, following the player's weight.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class SeesawPlatform : MonoBehaviour
{
    [SerializeField] private float maximumAngle = 17f;
    [SerializeField] private float tiltSpeed = 32f;
    private Rigidbody2D body;
    private BoxCollider2D surface;
    private PlayerRespawn respawn;
    private Transform rider;
    private float lastContact;
    private float startingAngle;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>(); surface = GetComponent<BoxCollider2D>();
        startingAngle = body.rotation;
        body.bodyType = RigidbodyType2D.Kinematic; body.gravityScale = 0;
        body.constraints = RigidbodyConstraints2D.None;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
    }
    private void Start()
    {
        respawn = FindAnyObjectByType<PlayerRespawn>();
        if (respawn != null) respawn.Respawned += ResetPlatform;
    }
    private void OnDestroy() { if (respawn != null) respawn.Respawned -= ResetPlatform; }
    private void OnCollisionEnter2D(Collision2D hit) { TrackRider(hit); }
    private void OnCollisionStay2D(Collision2D hit) { TrackRider(hit); }
    private void TrackRider(Collision2D hit)
    {
        var player = hit.gameObject.GetComponentInParent<PlayerMovement>();
        if (player == null) return;
        foreach (var contact in hit.contacts)
        {
            Vector2 local = transform.InverseTransformPoint(contact.point);
            // Side and underside contacts cannot operate the seesaw.
            if (local.y < surface.offset.y + surface.size.y * 0.5f - 0.12f) continue;
            rider = player.transform; lastContact = Time.fixedTime; return;
        }
    }
    private void FixedUpdate()
    {
        float target = startingAngle;
        if (rider != null && Time.fixedTime - lastContact < 0.1f)
        {
            float x = transform.InverseTransformPoint(rider.position).x - surface.offset.x;
            target -= Mathf.Clamp(x / (surface.size.x * 0.5f), -1, 1) * maximumAngle;
        }
        body.MoveRotation(Mathf.MoveTowardsAngle(body.rotation, target, tiltSpeed * Time.fixedDeltaTime));
    }
    public void ResetPlatform()
    {
        rider = null; lastContact = float.NegativeInfinity;
        body.rotation = startingAngle; body.angularVelocity = 0;
    }
}
