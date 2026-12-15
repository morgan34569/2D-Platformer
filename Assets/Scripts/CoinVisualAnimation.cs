// Developed with AI assistance (OpenAI Codex).
using UnityEngine;

public class CoinVisualAnimation : MonoBehaviour
{
    [SerializeField] private Transform visualTransform;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float spinCyclesPerSecond = 1.8f;
    [SerializeField] private float bobHeight = 0.08f;

    private Vector3 initialLocalPosition;
    private Vector3 initialLocalScale;

    private void Awake()
    {
        if (visualTransform == null)
        {
            visualTransform = transform;
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        initialLocalPosition = visualTransform.localPosition;
        initialLocalScale = visualTransform.localScale;
    }

    private void Update()
    {
        float angle = Time.time * spinCyclesPerSecond * Mathf.PI * 2f;
        float facing = Mathf.Cos(angle);
        float spinWidth = Mathf.Max(0.12f, Mathf.Abs(facing));
        float shine = (Mathf.Sin(angle) + 1f) * 0.5f;

        Vector3 scale = initialLocalScale;
        scale.x *= spinWidth;
        visualTransform.localScale = scale;

        Vector3 position = initialLocalPosition;
        position.y += Mathf.Sin(angle) * bobHeight;
        visualTransform.localPosition = position;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = facing < 0f;
            spriteRenderer.color = Color.Lerp(new Color(1f, 0.78f, 0.24f), Color.white, shine);
        }
    }
}