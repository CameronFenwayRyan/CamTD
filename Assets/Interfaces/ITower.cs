using UnityEngine;

public interface ITower : IDamageable
{
    bool IsPlaced { get; set; }
    void OnPlaced();
    float MaxHealth { get; }
    float CurrentHealth { get; }
}
