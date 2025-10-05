using System.Collections.Generic;
using UnityEngine;

public interface IShooter : ITower
{
    float FireRate { get; }
    float DetectionRange { get; }
    bool ZombieInRange();
    void Shoot();
}
