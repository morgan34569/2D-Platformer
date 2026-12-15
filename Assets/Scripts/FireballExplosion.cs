// Developed with AI assistance (OpenAI Codex).
using System.Collections;
using UnityEngine;

// Plays the explosion frames from the existing Effects_23 sprite strip.
public class FireballExplosion : MonoBehaviour
{
    // Pixel boundaries within the 755-pixel-wide explosion strip.
    private static readonly float[] FrameEdges = { 0f, 105f, 205f, 309f, 417f, 515f, 608f, 755f };

    private SpriteRenderer visual;
    private Sprite[] frames;

    public void Play(Sprite strip, SpriteRenderer projectileRenderer, float duration)
    {
        visual = gameObject.AddComponent<SpriteRenderer>();
        if (projectileRenderer != null)
        {
            visual.sharedMaterial = projectileRenderer.sharedMaterial;
            visual.sortingLayerID = projectileRenderer.sortingLayerID;
            visual.sortingOrder = projectileRenderer.sortingOrder + 1;
        }

        Rect source = strip.textureRect;
        frames = new Sprite[FrameEdges.Length - 1];
        for (int i = 0; i < frames.Length; i++)
        {
            float left = source.x + source.width * FrameEdges[i] / 755f;
            float right = source.x + source.width * FrameEdges[i + 1] / 755f;
            Rect frame = new Rect(left, source.y, right - left, source.height);
            frames[i] = Sprite.Create(
                strip.texture,
                frame,
                new Vector2(0.5f, 0.5f),
                strip.pixelsPerUnit,
                0,
                SpriteMeshType.FullRect
            );
        }

        transform.localScale = Vector3.one * 0.8f;
        StartCoroutine(PlayFrames(Mathf.Max(0.05f, duration)));
    }

    private IEnumerator PlayFrames(float duration)
    {
        float frameTime = duration / frames.Length;
        for (int i = 0; i < frames.Length; i++)
        {
            visual.sprite = frames[i];
            yield return new WaitForSeconds(frameTime);
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (frames == null) return;
        foreach (Sprite frame in frames)
        {
            if (frame != null) Destroy(frame);
        }
    }
}
