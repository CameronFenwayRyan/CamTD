using UnityEngine;

public abstract class BaseShooter : MonoBehaviour, IShooter
{
    // Projectile Settings
    [SerializeField] protected GameObject projectilePrefab;
    [SerializeField] protected Transform firePoint;
    [SerializeField] protected float projectileSpeed = 5f;
    [SerializeField] protected float projectileDamage = 10f;

    // Shooting Settings
    [SerializeField] protected float fireRate = 1.5f;
    [SerializeField] protected float detectionRange = 10f;
    [SerializeField] protected LayerMask zombieLayer;

    protected float nextFireTime = 0f;
    public float FireRate => fireRate;
    public float DetectionRange => detectionRange;
    public bool IsPlaced { get; set; } = false;

    protected virtual void Update()
    {
        if (!IsPlaced) return; // Don't update if is not placed

        //if (Time.time >= nextFireTime && ZombieInRange())
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    public virtual void OnPlaced()
    {
        IsPlaced = true;
    }

    public virtual bool ZombieInRange()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            firePoint.position,
            Vector2.right,
            detectionRange,
            zombieLayer
        );

        return hit.collider != null;
    }

    public abstract void Shoot();

    protected virtual IProjectile CreateProjectile()
    {
        GameObject projectileObj = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        IProjectile projectile = projectileObj.GetComponent<IProjectile>();
        if (projectile == null)
        {
            Debug.LogError("Projectile prefab doesn't have an IProjectile component!");
            Destroy(projectileObj);
        }

        return projectile;
    }

    protected virtual void OnDrawGizmosSelected()
    {
        if (firePoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(firePoint.position, firePoint.position + Vector3.right * detectionRange);
        }
    }
}
