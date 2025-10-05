using UnityEngine;

public interface ITower
{
    bool IsPlaced { get; set; }
    void OnPlaced();
}
