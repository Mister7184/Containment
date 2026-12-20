using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField, Min(0f)]
    private float _invulnerabilityDuration;

    private float _invulnerableUntil;

    public event Action<Vector3> Damaged;
    public event Action Died;
    public event Action<int, int> Changed;

    public int Current { get; private set; }

    public int Max { get; private set; }

    public bool IsAlive => Current > 0;

    public Vector3 Position => transform.position;

    public void ResetTo(int maxHealth)
    {
        Max = Mathf.Max(0, maxHealth);
        Current = Max;

        _invulnerableUntil = float.NegativeInfinity;

        Changed?.Invoke(Current, Max);
    }

    public bool TryTakeDamage(int damage, Vector3 sourcePosition)
    {
        if (IsAlive == false || damage <= 0)
            return false;

        if (Time.time < _invulnerableUntil)
            return false;

        Current = Mathf.Max(0, Current - damage);

        _invulnerableUntil =
            Time.time + _invulnerabilityDuration;

        Changed?.Invoke(Current, Max);

        if (IsAlive)
            Damaged?.Invoke(sourcePosition);
        else
            Died?.Invoke();

        return true;
    }
}