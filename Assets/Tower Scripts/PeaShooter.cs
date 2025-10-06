using UnityEngine;

public class PeaShooter : BaseShooter
{
    public override void Shoot()
    {
        IProjectile projectile = CreateProjectile();

        if (projectile != null)
        {
            projectile.BaseDamage = projectileDamage;
            projectile.Velocity = Vector2.right * projectileSpeed;
        }
    }
}
