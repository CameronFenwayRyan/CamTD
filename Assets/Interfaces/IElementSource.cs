using UnityEngine;

public interface IElementSource
{
    ElementType GetElementType();
    bool CanAffectProjectiles();
}
