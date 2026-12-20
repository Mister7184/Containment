using System;
using UnityEngine;

[DefaultExecutionOrder(-200)]
[RequireComponent(typeof(Health))]
public sealed class CharacterState : MonoBehaviour
{
    [SerializeField, Min(1)] private int _maxHealth = 5;
    [SerializeField, Min(0.01f)] private float _hitDuration = 0.2f;

    private Health _health;
    private float _stunnedUntil;

    public event Action Interrupted;
    public event Action<float> Hit;

    public bool IsAlive => _health.IsAlive;
    public bool CanAct => IsAlive && Time.time >= _stunnedUntil;

    private void Awake() => _health = GetComponent<Health>();

    private void OnEnable()
    {
        _stunnedUntil = 0f;
        _health.ResetTo(_maxHealth);
        _health.Damaged += OnDamaged;
        _health.Died += OnDeath;
    }

    private void OnDisable()
    {
        _health.Damaged -= OnDamaged;
        _health.Died -= OnDeath;
    }

    private void OnDamaged(Vector3 source)
    {
        _stunnedUntil = Time.time + _hitDuration;
        Interrupted?.Invoke();
        Hit?.Invoke(_hitDuration);
    }

    private void OnDeath() => Interrupted?.Invoke();
}
