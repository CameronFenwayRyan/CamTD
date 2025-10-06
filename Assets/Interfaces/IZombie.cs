using UnityEngine;

public interface IZombie : IDamageable
{
    float MoveSpeed { get; }
    float AttackDamage { get; }
    float AttackRange { get; }
    float MaxHealth { get; }
    void Move();
    void Attack(ITower target);
}
