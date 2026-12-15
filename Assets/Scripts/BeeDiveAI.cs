using UnityEngine;

// AI-assisted code. Flying enemy: patrol, X-range sensing, dive and return.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class BeeDiveAI : MonoBehaviour
{
    public enum FlightState { Patrol, Windup, Dive, Recover, Return }
    [SerializeField] private Sprite[] flyFrames;
    [SerializeField] private Sprite attackSprite;
    [SerializeField] private float patrolHalfWidth = 1.2f;
    [SerializeField] private float detectionXRange = 6f;
    [SerializeField] private float detectionDepth = 8f;
    [SerializeField] private float patrolSpeed = 1.3f;
    [SerializeField] private float diveSpeed = 7f;
    [SerializeField] private float returnSpeed = 3.5f;
    [SerializeField] private float windupTime = 0.35f;
    [SerializeField] private float attackCooldown = 2.5f;
    private Rigidbody2D body;
    private SpriteRenderer visual;
    private EnemyHealth health;
    private PlayerMovement player;
    private PlayerRespawn respawn;
    private Vector2 home, diveTarget;
    private float stateStarted, nextAttack, patrolClock;
    public FlightState State { get; private set; }
    public Vector2 HomePosition => home;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>(); visual = GetComponent<SpriteRenderer>(); health = GetComponent<EnemyHealth>();
        home = body.position;
        body.bodyType = RigidbodyType2D.Kinematic; body.gravityScale = 0;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
    }
    private void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        if (player != null) { respawn = player.GetComponent<PlayerRespawn>(); if (respawn != null) respawn.Respawned += ResetFlight; }
        nextAttack = Time.time + 1f;
    }
    private void OnDestroy() { if (respawn != null) respawn.Respawned -= ResetFlight; }
    private void Enter(FlightState state) { body.linearVelocity = Vector2.zero; State = state; stateStarted = Time.time; }
    private bool FlyTo(Vector2 point, float speed)
    {
        float factor = health != null ? health.SpeedMultiplier : 1;
        Vector2 next = Vector2.MoveTowards(body.position, point, speed * factor * Time.fixedDeltaTime);
        float dx = next.x - body.position.x;
        if (Mathf.Abs(dx) > .002f) visual.flipX = dx < 0;
        body.MovePosition(next);
        return Vector2.Distance(next, point) < .04f;
    }
    private void FixedUpdate()
    {
        if (player == null) player = FindAnyObjectByType<PlayerMovement>();
        float elapsed = Time.time - stateStarted;
        switch (State)
        {
            case FlightState.Patrol:
                patrolClock += Time.fixedDeltaTime * patrolSpeed;
                FlyTo(home + new Vector2(Mathf.Sin(patrolClock) * patrolHalfWidth, Mathf.Sin(patrolClock * 2) * .12f), patrolSpeed);
                if (player != null && Time.time >= nextAttack)
                {
                    Vector2 delta = (Vector2)player.transform.position - body.position;
                    if (Mathf.Abs(delta.x) <= detectionXRange && delta.y < .6f && delta.y > -detectionDepth)
                        Enter(FlightState.Windup);
                }
                break;
            case FlightState.Windup:
                if (player != null) visual.flipX = player.transform.position.x < transform.position.x;
                if (elapsed >= windupTime)
                {
                    diveTarget = player != null ? (Vector2)player.transform.position : body.position + Vector2.down * 3;
                    Enter(FlightState.Dive);
                }
                break;
            case FlightState.Dive:
                if (FlyTo(diveTarget, diveSpeed) || elapsed > 1.5f) Enter(FlightState.Recover);
                break;
            case FlightState.Recover:
                if (elapsed >= .2f) Enter(FlightState.Return);
                break;
            case FlightState.Return:
                if (FlyTo(home, returnSpeed))
                { patrolClock = 0; nextAttack = Time.time + attackCooldown; Enter(FlightState.Patrol); }
                break;
        }
        if ((State == FlightState.Dive || State == FlightState.Windup) && attackSprite != null) visual.sprite = attackSprite;
        else if (flyFrames != null && flyFrames.Length > 0) visual.sprite = flyFrames[(int)(Time.time * 10) % flyFrames.Length];
    }
    private void OnCollisionEnter2D(Collision2D hit)
    {
        // PlayerStomp owns damage/power-up loss. The bee only changes its flight state.
        if (State == FlightState.Dive && hit.gameObject.GetComponentInParent<PlayerMovement>() != null) Enter(FlightState.Recover);
    }
    private void ResetFlight()
    {
        body.position = home; body.linearVelocity = Vector2.zero; patrolClock = 0;
        nextAttack = Time.time + 1.5f; Enter(FlightState.Patrol);
    }
}
