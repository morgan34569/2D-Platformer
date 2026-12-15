using System.Collections;
using UnityEngine;

// AI-assisted code. Saves the checkpoint once and animates its activation.
[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    private bool activated;
    public bool IsActivated => activated;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;
        var player = other.GetComponentInParent<PlayerRespawn>();
        if (player == null) return;
        player.SetCheckpoint(player.transform.position);
        activated = true;
        StartCoroutine(AnimateActivation());
    }
    private IEnumerator AnimateActivation()
    {
        var renderer = GetComponentInChildren<SpriteRenderer>();
        if (renderer == null) yield break;
        Transform visual = renderer.transform;
        Vector3 position = visual.localPosition, scale = visual.localScale;
        Quaternion rotation = visual.localRotation;
        Color color = renderer.color;
        float elapsed = 0;
        while (elapsed < .9f)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / .9f);
            float wave = Mathf.Sin(t * Mathf.PI * 4) * (1-t);
            visual.localPosition = position + Vector3.up * (Mathf.Sin(t * Mathf.PI) * .25f);
            visual.localRotation = rotation * Quaternion.Euler(0,0,wave * 12);
            visual.localScale = scale * (1 + Mathf.Sin(t * Mathf.PI) * .12f);
            renderer.color = Color.Lerp(color, new Color(1,.9f,.3f,color.a), Mathf.Sin(t * Mathf.PI));
            yield return null;
        }
        visual.localPosition = position; visual.localScale = scale; visual.localRotation = rotation; renderer.color = color;
    }
}
