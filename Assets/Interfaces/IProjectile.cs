using System.Collections.Generic;
using UnityEngine;

public interface IProjectile
{
    float BaseDamage { get; set; }
    List<ElementType> ActiveElements { get; }
    Vector2 Velocity { get; set; }
    GameObject GameObject { get; }

    void ApplyElement(ElementType element);
    void DealDamage(IDamageable target);
    void UpdateVisuals();
}
