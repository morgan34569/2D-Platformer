// Developed with AI assistance (OpenAI Codex).
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class DisappearingPlatform : MonoBehaviour
{
    [SerializeField] private float disappearDelay = 0.5f;
    private BoxCollider2D surface;
    private SpriteRenderer[] visuals;
    private Color[] originalColors;
    private PlayerRespawn respawn;
    private bool activated;
    private void Awake()
    {
        surface = GetComponent<BoxCollider2D>();
        visuals = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[visuals.Length];
        for (int i = 0; i < visuals.Length; i++) originalColors[i] = visuals[i].color;
    }
    private void Start()
    {
        respawn = FindAnyObjectByType<PlayerRespawn>();
        if (respawn != null) respawn.Respawned += ResetPlatform;
    }
    private void OnDestroy() { if (respawn != null) respawn.Respawned -= ResetPlatform; }
    private void OnCollisionEnter2D(Collision2D hit) { CheckTop(hit); }
    private void OnCollisionStay2D(Collision2D hit) { CheckTop(hit); }
    private void CheckTop(Collision2D hit)
    {
        if (activated || hit.gameObject.GetComponentInParent<PlayerMovement>() == null) return;
        if (hit.rigidbody != null && hit.rigidbody.linearVelocity.y > 0.2f) return;
        foreach (var contact in hit.contacts)
        {
            Vector2 local = transform.InverseTransformPoint(contact.point);
            if (local.y < surface.offset.y + surface.size.y * 0.5f - 0.08f) continue;
            activated = true; StartCoroutine(Disappear()); return;
        }
    }
    private IEnumerator Disappear()
    {
        float elapsed = 0;
        while (elapsed < disappearDelay)
        {
            elapsed += Time.deltaTime;
            for (int i = 0; i < visuals.Length; i++)
            {
                Color color = originalColors[i]; color.a *= Mathf.Lerp(1, 0.25f, elapsed / disappearDelay);
                visuals[i].color = color;
            }
            yield return null;
        }
        surface.enabled = false;
        foreach (var visual in visuals) visual.enabled = false;
    }
    public void ResetPlatform()
    {
        StopAllCoroutines(); activated = false; surface.enabled = true;
        for (int i = 0; i < visuals.Length; i++) { visuals[i].enabled = true; visuals[i].color = originalColors[i]; }
    }
}
