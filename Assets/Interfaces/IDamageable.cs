using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float damage);
    void ApplyStatusEffect(ElementType element, float duration);
}
