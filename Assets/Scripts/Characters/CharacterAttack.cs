using System;
using UnityEngine;

[RequireComponent(typeof(CharacterState))]
public sealed class CharacterAttack : MonoBehaviour
{
    [SerializeField, Min(1)] private int _damage = 1;
    [SerializeField, Min(0.1f)] private float _radius = 1.35f;
    [SerializeField, Min(0f)] private float _forwardOffset;
    [Header("Enemy attack / first player swing")]
    [SerializeField, Min(0.05f)] private float _attackDuration = 0.5f;
    [SerializeField, Range(0f, 1f)] private float _impactPoint = 0.36f;
    [SerializeField, Min(0f)] private float _cooldown = 0.65f;

    private CharacterState _state;
    private Vector3 _direction;
    private float _startedAt;
    private float _duration;
    private float _readyAt;

    public event Action<float> Started;
    public event Action<Vector3> Impacted;

    public int Damage => _damage;
    public int Step { get; private set; } // 0 Ч одиночный удар врага, 1Ц3 Ч герой.
    public bool Pending { get; private set; }
    public float Radius => _radius;
    public float ImpactPoint { get; private set; }
    public float EndsAt => _startedAt + _duration;
    public float Progress => Mathf.Clamp01((Time.time - _startedAt) / _duration);
    public Vector3 Center => transform.position + _direction * _forwardOffset;
    public bool IsAttacking => Pending || Time.time < EndsAt;
    public bool CanAttack => isActiveAndEnabled && _state.CanAct &&
                             !IsAttacking && Time.time >= _readyAt;

    private void Awake() => _state = GetComponent<CharacterState>();

    private void OnEnable()
    {
        _duration = Mathf.Max(0.05f, _attackDuration);
        ImpactPoint = _impactPoint;
        Step = 0;
        Cancel();
        _direction = transform.forward;
        _readyAt = 0f;
        _state.Interrupted += Cancel;
    }

    private void OnDisable()
    {
        _state.Interrupted -= Cancel;
        Cancel();
    }

    public void SetDirection(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.0001f)
            _direction = direction.normalized;
    }

    // ¬раг сохран€ет прежний интервал между началами атак.
    public bool TryStartAttack() => StartSwing(0, _attackDuration, _impactPoint);

    public bool TryStartFirst() => StartSwing(1, _attackDuration, _impactPoint);

    public bool TryStartNext(int step, float duration, float contact)
    {
        if (step < 2 || step > 3 || step != Step + 1)
            return false;

        return StartSwing(step, duration, contact);
    }

    private bool StartSwing(int step, float duration, float contact)
    {
        if (!CanAttack)
            return false;

        Step = step;
        _startedAt = Time.time;
        _duration = Mathf.Max(0.05f, duration);
        ImpactPoint = Mathf.Clamp01(contact);
        if (Step == 0)
            _readyAt = _startedAt + _cooldown;

        Pending = true;
        Started?.Invoke(_duration);
        return true;
    }

    public void EndSeries(float endedAt)
    {
        Cancel();
        Step = 0;
        _readyAt = Mathf.Max(_readyAt, endedAt + _cooldown);
    }

    public bool TryConsumeImpact(out Strike strike)
    {
        strike = default;
        if (!Pending || !_state.CanAct ||
            Time.time < _startedAt + _duration * ImpactPoint)
            return false;

        Pending = false;
        strike = new Strike(Center, transform.position, _radius, _damage);
        Impacted?.Invoke(strike.Center);
        return true;
    }

    private void Cancel()
    {
        Pending = false;
        _startedAt = float.NegativeInfinity;
    }
}

public readonly struct Strike
{
    public Vector3 Center { get; }
    public float Radius { get; }
    private readonly Vector3 _source;
    private readonly int _amount;

    public Strike(Vector3 center, Vector3 source, float radius, int damage)
    {
        Center = center;
        Radius = radius;
        _source = source;
        _amount = damage;
    }

    public bool TryHit(IDamageable target)
    {
        if (!target.IsAlive)
            return false;

        Vector3 delta = target.Position - Center;
        delta.y = 0f;
        return delta.sqrMagnitude <= Radius * Radius &&
               target.TryTakeDamage(_amount, _source);
    }
}