using System;
using UnityEngine;

[DefaultExecutionOrder(50)]
[RequireComponent(typeof(EnemyMover), typeof(CharacterAnimator), typeof(CharacterAttack))]
[RequireComponent(typeof(CharacterState), typeof(Health))]
public sealed class Enemy : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _attackDistance = 1.15f;
    [SerializeField] private Transform _visual;
    [SerializeField, Min(0f)] private float _rotationSpeed = 900f;

    private Health _health;
    private CharacterState _state;
    private CharacterAttack _attack;
    private CharacterAnimator _animator;
    private EnemyMover _mover;
    private Health _target;
    private Action<Enemy> _release;

    // Пул вызывает Initialize до первого Awake. Только сохраняем аргументы.
    public void Initialize(Health target, Action<Enemy> release)
    {
        _target = target;
        _release = release;
    }

    private void Awake()
    {
        _health = GetComponent<Health>();
        _state = GetComponent<CharacterState>();
        _attack = GetComponent<CharacterAttack>();
        _animator = GetComponent<CharacterAnimator>();
        _mover = GetComponent<EnemyMover>();
    }

    private void OnEnable()
    {
        _health.Died += OnDied;
        _state.Interrupted += Stop;
        if (_visual != null)
            _visual.localRotation = Quaternion.identity;
    }

    private void OnDisable()
    {
        _health.Died -= OnDied;
        _state.Interrupted -= Stop;
        _target = null;
        _release = null;
    }

    private void Update()
    {
        bool canAct = _state.CanAct && _target != null && _target.IsAlive;
        _animator.SetMovement(canAct ? _mover.Velocity : Vector3.zero, _mover.MaxSpeed);
        if (!canAct || _attack.IsAttacking)
        {
            Stop();
            return;
        }

        Vector3 delta = _target.Position - transform.position;
        delta.y = 0f;

        if (_visual != null && delta.sqrMagnitude > 0.0001f)
            _visual.rotation = Quaternion.RotateTowards(_visual.rotation,
                Quaternion.LookRotation(delta), _rotationSpeed * Time.deltaTime);

        float reach = Mathf.Min(_attackDistance, _attack.Radius);
        if (delta.sqrMagnitude > reach * reach)
        {
            _mover.Steer(delta);
            return;
        }

        Stop();
        _attack.TryStartAttack();
    }

    private void LateUpdate()
    {
        if (_attack.TryConsumeImpact(out Strike strike) && _target != null)
            strike.TryHit(_target);
    }

    private void Stop() => _mover.Steer(Vector3.zero);
    private void OnDied() => _release?.Invoke(this);
}