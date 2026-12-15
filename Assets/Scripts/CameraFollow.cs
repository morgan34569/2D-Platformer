using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
    [SerializeField] private float smoothTime = 0.2f;
    [SerializeField] private SpriteRenderer background;

    private Vector3 velocity;
    private Camera followCamera;

    private void Awake()
    {
        followCamera = GetComponent<Camera>();
        if (followCamera != null)
        {
            followCamera.clearFlags = CameraClearFlags.SolidColor;
            followCamera.backgroundColor = new Color(0f, 0.737f, 0.914f, 1f);
        }
        if (background == null)
        {
            GameObject backgroundObject = GameObject.Find("Backgrounds_0");
            if (backgroundObject != null)
                background = backgroundObject.GetComponent<SpriteRenderer>();
        }
    }

    public void LockView(Vector3 position, float size)
    {
        target = null;
        velocity = Vector3.zero;
        transform.position = position;
        Camera camera = GetComponent<Camera>();
        camera.orthographicSize = size;
    }
    private void LateUpdate()
    {
        if (target != null)
        {
            Vector3 targetPosition = target.position + offset;
            targetPosition.z = transform.position.z;
            transform.position = Vector3.SmoothDamp(
                transform.position, targetPosition, ref velocity, smoothTime);
        }

        FitBackgroundToCamera();
    }

    private void FitBackgroundToCamera()
    {
        if (followCamera == null || !followCamera.orthographic ||
            background == null || background.sprite == null) return;

        // 화면 비율을 유지하며 카메라 전체를 덮고, 카메라 이동에도 가장자리가 보이지 않게 한다.
        Bounds spriteBounds = background.sprite.bounds;
        if (spriteBounds.size.x <= 0f || spriteBounds.size.y <= 0f) return;

        float viewHeight = followCamera.orthographicSize * 2f;
        float viewWidth = viewHeight * followCamera.aspect;
        float scale = Mathf.Max(viewWidth / spriteBounds.size.x,
                               viewHeight / spriteBounds.size.y) * 1.02f;
        Transform backgroundTransform = background.transform;
        Vector3 parentScale = backgroundTransform.parent != null
            ? backgroundTransform.parent.lossyScale : Vector3.one;
        backgroundTransform.localScale = new Vector3(
            scale / Mathf.Max(Mathf.Abs(parentScale.x), 0.0001f),
            scale / Mathf.Max(Mathf.Abs(parentScale.y), 0.0001f),
            backgroundTransform.localScale.z);

        Vector3 center = backgroundTransform.TransformPoint(spriteBounds.center);
        Vector3 position = backgroundTransform.position;
        position.x += transform.position.x - center.x;
        position.y += transform.position.y - center.y;
        backgroundTransform.position = position;
    }
}


