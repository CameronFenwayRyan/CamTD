using UnityEngine;

public class StandardProjectile : BaseProjectile
{
    public override void DealDamage(IDamageable target)
    {
        float totalDamage = baseDamage;

        foreach (var element in activeElements)
        {
            totalDamage *= GetElementMultiplier(element, target);
            target.ApplyStatusEffect(element, 2f);
        }

        target.TakeDamage(totalDamage);
        Destroy(gameObject);
    }
}
