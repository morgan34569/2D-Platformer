using TMPro;
// Developed with AI assistance (OpenAI Codex).
using UnityEngine;
using UnityEngine.UI;

public class RuinsGate : MonoBehaviour
{
    [SerializeField] private GameFlowManager flow;
    [SerializeField] private GameObject key;
    [SerializeField] private TextMesh label;
    [SerializeField, Min(1)] private int requiredKeys = 1;
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private SpriteRenderer portalVisual;
    [SerializeField] private Color lockedPortalColor = new Color(1f, 0.15f, 0.15f, 1f);
    public int CollectedKeys => collected;
    public int RequiredKeys => requiredKeys;
    public event System.Action KeysChanged;
    private int collected;
    private bool unlocked;
    private bool rejectedEntry;
    private Color normalPortalColor;
    private Material portalMaterial;
    private Material originalMaterial;

    private void Awake()
    {
        // Tint only the portal renderer; scenery, HUD and other sprites keep their colours.
        if (portalVisual == null) portalVisual = GetComponent<SpriteRenderer>();
        if (portalVisual != null)
        {
            normalPortalColor = portalVisual.color;
            var shader = Resources.Load<Shader>("PortalLockedTint");
            if (gameObject.scene.name == "Stage2" && shader != null)
            {
                originalMaterial = portalVisual.sharedMaterial;
                portalMaterial = new Material(shader);
                portalVisual.sharedMaterial = portalMaterial;
            }
        }
    }
    private void Start() { Refresh(); }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() == null) return;
        if (unlocked)
        {
            if (flow != null) flow.CompleteLevel();
        }
        else
        {
            rejectedEntry = true;
            RefreshPortalColor();
        }
    }
    public void Unlock()
    {
        if (unlocked) return;
        collected++;
        unlocked = collected >= requiredKeys;
        if (requiredKeys == 1 && key != null) Destroy(key);
        Refresh();
    }
    private void Refresh()
    {
        string message = unlocked ? "GATE OPEN" : "KEYS " + collected + " / " + requiredKeys;
        if (label != null) label.text = message;
        if (objectiveText != null) objectiveText.text = message;
        RefreshPortalColor();
        KeysChanged?.Invoke();
    }
    private void OnDestroy()
    {
        if (portalMaterial == null) return;
        if (portalVisual != null) portalVisual.sharedMaterial = originalMaterial;
        Destroy(portalMaterial);
    }
    private void RefreshPortalColor()
    {
        if (portalVisual == null || gameObject.scene.name != "Stage2") return;
        if (portalMaterial != null) portalMaterial.SetFloat("_Locked", rejectedEntry && !unlocked ? 1f : 0f);
        else portalVisual.color = rejectedEntry && !unlocked ? lockedPortalColor : normalPortalColor;
    }
}
