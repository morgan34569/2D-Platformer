using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private GameObject fireballPrefab;
    [SerializeField] private GameObject iceProjectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 0.4f;

    private PlayerPowerUp powerUp;
    private PlayerMovement movement;
    private Animator animator;
    private float nextFireTime;

    private void Awake()
    {
        powerUp = GetComponent<PlayerPowerUp>();
        movement = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || powerUp == null || movement == null || firePoint == null ||
            (!powerUp.CanShootFireballs && !powerUp.CanShootIce) ||
            !Input.GetKeyDown(KeyCode.F) || Time.time < nextFireTime)
        {
            return;
        }

        bool shootIce = powerUp.CanShootIce;
        GameObject projectilePrefab = shootIce ? iceProjectilePrefab : fireballPrefab;
        if (projectilePrefab == null) return;

        float direction = movement.FacingDirection;
        Vector3 localOffset = firePoint.localPosition;
        localOffset.x = Mathf.Abs(localOffset.x) * direction;
        Vector3 spawnPosition = transform.TransformPoint(localOffset);

        GameObject projectileObject = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        if (shootIce)
        {
            IceProjectile projectile = projectileObject.GetComponent<IceProjectile>();
            if (projectile == null) { Destroy(projectileObject); return; }
            projectile.Launch(direction);
        }
        else
        {
            FireballProjectile projectile = projectileObject.GetComponent<FireballProjectile>();
            if (projectile == null) { Destroy(projectileObject); return; }
            projectile.Launch(direction);
        }

        if (animator != null) animator.SetTrigger("Shoot");
        GameAudio.Play(GameSound.Shot);
        nextFireTime = Time.time + fireCooldown;
    }
}