using UnityEngine;

public interface IDamageable
{
    Vector3 Position { get; }

    bool IsAlive { get; }

    bool TryTakeDamage(int damage, Vector3 sourcePosition);
}