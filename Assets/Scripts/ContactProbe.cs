using UnityEngine;

// Временная диагностика на одном Enemy. Совместима и с исходным Knockback.
[RequireComponent(typeof(Rigidbody), typeof(Health))]
public sealed class ContactProbe : MonoBehaviour
{
    private Rigidbody _body;
    private Health _health;
    private Knockback _knockback;
    private float _damagedAt;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
        _health = GetComponent<Health>();
        _knockback = GetComponent<Knockback>();
    }

    private void OnEnable()
    {
        _damagedAt = float.NegativeInfinity;
        _health.Damaged += LogDamage;
    }

    private void OnDisable() => _health.Damaged -= LogDamage;

    private void LogDamage(Vector3 source)
    {
        _damagedAt = Time.time;
        Debug.Log($"Damage {name} t={Time.time:F3} hp={_health.Current} source={source}", this);
    }

    private void OnCollisionEnter(Collision other)
    {
        bool pushed = _knockback != null && _knockback.IsActive;
        Debug.Log($"Contact {name} t={Time.time:F3} with={other.collider.name} " +
            $"layer={LayerMask.LayerToName(other.collider.gameObject.layer)} " +
            $"impulse={other.impulse.magnitude:F3} relative={other.relativeVelocity.magnitude:F2} " +
            $"speed={_body.velocity.magnitude:F2} knockback={pushed} lastDamage={_damagedAt:F3}", this);
    }
}
