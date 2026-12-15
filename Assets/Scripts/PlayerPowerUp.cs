using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
public class PlayerPowerUp : MonoBehaviour
{
    private enum FlowerPower { None, Fire, Ice }

    public bool CanShootFireballs => flowerPower == FlowerPower.Fire;
    public bool CanShootIce => flowerPower == FlowerPower.Ice;
    public bool HasPowerUp => isBig || flowerPower != FlowerPower.None;

    [SerializeField] private float hitInvulnerabilityDuration = 0.8f;
    [SerializeField] private float knockbackHorizontalSpeed = 5f;
    [SerializeField] private float knockbackVerticalSpeed = 3f;
    [SerializeField] private float knockbackControlLock = 0.25f;

    private Vector3 originalScale;
    private bool isBig;
    private FlowerPower flowerPower;
    private float hitInvulnerabilityTimer;
    private Rigidbody2D rb;
    private PlayerMovement playerMovement;
    private SpriteRenderer playerSprite;
    private ParticleSystem fireAura;
    private Material fireAuraMaterial;

    private void Awake()
    {
        originalScale = transform.localScale;
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
        playerSprite = GetComponent<SpriteRenderer>();
        CreateFireAura();
    }

    private void Update()
    {
        if (hitInvulnerabilityTimer > 0f)
        {
            hitInvulnerabilityTimer -= Time.deltaTime;
        }
    }

    private void OnDestroy()
    {
        if (fireAuraMaterial != null)
        {
            Destroy(fireAuraMaterial);
        }
    }

    public void CollectMushroom()
    {
        isBig = true;
        UpdateScale();
    }

    public void CollectFireFlower()
    {
        isBig = true;
        flowerPower = FlowerPower.Fire;
        SetAuraPalette(false);
        SetFireAura(true);
        UpdateScale();
    }

    public void CollectIceFlower()
    {
        isBig = true;
        flowerPower = FlowerPower.Ice;
        SetAuraPalette(true);
        SetFireAura(true);
        UpdateScale();
    }

    public void LosePowerUps()
    {
        isBig = false;
        flowerPower = FlowerPower.None;
        SetFireAura(false);
        UpdateScale();
    }

    public void ResetForRespawn()
    {
        LosePowerUps();
        hitInvulnerabilityTimer = 0f;
    }

    // Returns true when the hit was absorbed by a power-up or invulnerability.
    public bool HandleEnemyContact(Vector2 enemyPosition)
    {
        if (hitInvulnerabilityTimer > 0f)
        {
            return true;
        }

        if (flowerPower != FlowerPower.None)
        {
            // First hit: lose flower power but stay big.
            flowerPower = FlowerPower.None;
            SetFireAura(false);
            UpdateScale();
        }
        else if (isBig)
        {
            // Second hit: lose the mushroom-sized state and return to the original size.
            LosePowerUps();
        }
        else
        {
            return false;
        }

        hitInvulnerabilityTimer = hitInvulnerabilityDuration;
        ApplyHitKnockback(enemyPosition);
        return true;
    }

    private void CreateFireAura()
    {
        GameObject auraObject = new GameObject("Fire Power Aura");
        auraObject.transform.SetParent(transform, false);
        auraObject.transform.localPosition = Vector3.zero;

        fireAura = auraObject.AddComponent<ParticleSystem>();
        fireAura.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystem.MainModule main = fireAura.main;
        main.loop = true;
        main.playOnAwake = false;
        main.duration = 1f;
        main.maxParticles = 36;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.35f, 0.8f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);

        ParticleSystem.EmissionModule emission = fireAura.emission;
        emission.rateOverTime = 8f;

        ParticleSystem.ShapeModule shape = fireAura.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.42f;
        shape.radiusThickness = 0f;

        ParticleSystem.VelocityOverLifetimeModule velocity = fireAura.velocityOverLifetime;
        velocity.enabled = true;
        velocity.x = new ParticleSystem.MinMaxCurve(0f);
        velocity.y = new ParticleSystem.MinMaxCurve(0.55f);

        ParticleSystem.ColorOverLifetimeModule color = fireAura.colorOverLifetime;
        color.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(1f, 0.2f, 0.02f), 0f),
                new GradientColorKey(new Color(1f, 0.85f, 0.12f), 0.55f),
                new GradientColorKey(new Color(1f, 0.3f, 0.02f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.9f, 0f),
                new GradientAlphaKey(0.7f, 0.65f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        color.color = gradient;

        ParticleSystemRenderer particleRenderer = auraObject.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        if (playerSprite != null)
        {
            particleRenderer.sortingLayerID = playerSprite.sortingLayerID;
            particleRenderer.sortingOrder = playerSprite.sortingOrder + 1;
        }

        Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (particleShader != null)
        {
            fireAuraMaterial = new Material(particleShader)
            {
                name = "Fire Power Aura (Runtime)"
            };
            particleRenderer.material = fireAuraMaterial;
        }

        fireAura.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void SetAuraPalette(bool ice)
    {
        if (fireAura == null) return;
        ParticleSystem.ColorOverLifetimeModule color = fireAura.colorOverLifetime;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            ice
                ? new[]
                {
                    new GradientColorKey(new Color(0.18f, 0.72f, 1f), 0f),
                    new GradientColorKey(new Color(0.65f, 0.94f, 1f), 0.55f),
                    new GradientColorKey(new Color(0.15f, 0.45f, 1f), 1f)
                }
                : new[]
                {
                    new GradientColorKey(new Color(1f, 0.2f, 0.02f), 0f),
                    new GradientColorKey(new Color(1f, 0.85f, 0.12f), 0.55f),
                    new GradientColorKey(new Color(1f, 0.3f, 0.02f), 1f)
                },
            new[]
            {
                new GradientAlphaKey(0.9f, 0f),
                new GradientAlphaKey(0.7f, 0.65f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        color.color = gradient;
    }
    private void SetFireAura(bool enabled)
    {
        if (fireAura == null)
        {
            return;
        }

        if (enabled)
        {
            fireAura.Clear(true);
            fireAura.Play(true);
        }
        else
        {
            fireAura.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void ApplyHitKnockback(Vector2 enemyPosition)
    {
        float pushDirection = Mathf.Sign(transform.position.x - enemyPosition.x);
        if (Mathf.Approximately(pushDirection, 0f))
        {
            pushDirection = playerMovement != null ? -playerMovement.FacingDirection : 1f;
        }

        Vector2 knockbackVelocity = new Vector2(
            pushDirection * knockbackHorizontalSpeed,
            knockbackVerticalSpeed
        );

        if (playerMovement != null)
        {
            playerMovement.ApplyKnockback(knockbackVelocity, knockbackControlLock);
        }
        else if (rb != null)
        {
            rb.linearVelocity = knockbackVelocity;
        }
    }

    private void UpdateScale()
    {
        transform.localScale = isBig
            ? originalScale * 1.2f
            : originalScale;
    }
}