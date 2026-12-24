using System;
using UnityEngine;

[DefaultExecutionOrder(-80)]
[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider), typeof(Health))]
[RequireComponent(typeof(CharacterState), typeof(CharacterAttack))]
public sealed class PlayerMobility : MonoBehaviour
{
    private const float Skin = 0.025f;
    [SerializeField] private LayerMask _walls;

    [Header("Shift")]
    [SerializeField, Min(0.1f)] private float _rollDistance = 2.4f;
    [SerializeField, Min(0.05f)] private float _rollDuration = 0.36f;
    [SerializeField, Min(0f)] private float _rollCooldown = 0.65f;
    [SerializeField] private bool _dodgeProtection = true;
    [SerializeField, Min(0f)] private float _safeDelay = 0.06f;
    [SerializeField, Min(0f)] private float _safeDuration = 0.16f;

    [Header("Space")]
    [SerializeField, Min(0.1f)] private float _dashDistance = 5.4f;
    [SerializeField, Min(0.05f)] private float _dashDuration = 0.18f;
    [SerializeField, Min(0f)] private float _dashCooldown = 3f;
    [SerializeField, Min(0.1f)] private float _dashRadius = 0.70f;
    [SerializeField, Min(0f)] private float _dashPush = 1.8f;

    private readonly DashSweep _sweep = new();
    private CharacterState _state;
    private CharacterAttack _attack;
    private Health _health;
    private Rigidbody _body;
    private CapsuleCollider _capsule;
    private int _dashLayer;
    private int _enemyLayer;
    private int _savedLayer;
    private float _rollReady;
    private float _dashReady;
    private float _speed;
    private float _remaining;
    private Vector3 _sampleStart;
    private bool _pendingStep;

    public event Action<bool, float> Started;
    public event Action Ended;

    public bool IsActive { get; private set; }
    public bool IsDashing { get; private set; }
    public Vector3 Direction { get; private set; }

    private void Awake()
    {
        _state = GetComponent<CharacterState>();
        _attack = GetComponent<CharacterAttack>();
        _health = GetComponent<Health>();
        _body = GetComponent<Rigidbody>();
        _capsule = GetComponent<CapsuleCollider>();
        _dashLayer = LayerMask.NameToLayer("PlayerDash");
        _enemyLayer = LayerMask.NameToLayer("Enemy");
        if (_walls.value == 0 || _enemyLayer < 0)
            Debug.LogError("PlayerMobility: assign Walls and create Enemy layer.", this);
        else if (!DashConfigured())
            Debug.LogError("Disable PlayerDash x Enemy in the collision matrix.", this);
    }

    private bool DashConfigured() => _dashLayer >= 0 && _enemyLayer >= 0 &&
        Physics.GetIgnoreLayerCollision(_dashLayer, _enemyLayer);

    private void OnEnable() => _state.Interrupted += Stop;

    private void OnDisable()
    {
        _state.Interrupted -= Stop;
        Stop();
    }

    private bool Available => isActiveAndEnabled && !IsActive &&
        _state.CanAct && !_attack.IsAttacking && _walls.value != 0 && _enemyLayer >= 0;

    public bool TryRoll(Vector3 input, Vector3 forward)
    {
        if (!Available || Time.time < _rollReady)
            return false;

        Vector3 direction = input.sqrMagnitude > 0.01f ? input : forward;
        if (!Begin(false, direction, _rollDistance, _rollDuration))
            return false;

        if (_dodgeProtection)
            _health.BeginDodge(_safeDelay, _safeDuration);
        return true;
    }

    public bool TryDash(Vector3 forward)
    {
        if (!Available || Time.time < _dashReady || !DashConfigured())
            return false;

        return Begin(true, forward, _dashDistance, _dashDuration);
    }

    private bool Begin(bool dash, Vector3 direction, float distance, float duration)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f)
            return false;

        // Старт внутри стены требует отдельной проверки до CapsuleCast.
        GetCapsule(out Vector3 top, out Vector3 bottom);
        if (Physics.CheckCapsule(top, bottom, _capsule.radius, _walls,
            QueryTriggerInteraction.Ignore))
            return false;

        Direction = direction.normalized;
        IsActive = true;
        IsDashing = dash;
        _remaining = distance;
        _speed = distance / duration;
        _pendingStep = false;
        if (dash)
        {
            _savedLayer = gameObject.layer;
            gameObject.layer = _dashLayer;
            _sweep.Begin(1 << _enemyLayer, _walls, _dashRadius, _dashPush,
                _attack.Damage * 2, Direction);
        }
        Started?.Invoke(dash, duration);
        return true;
    }

    // PlayerMover вызывает один раз перед каждым физическим шагом.
    public bool TryStep(out Vector3 velocity)
    {
        SampleCompletedStep();
        velocity = Vector3.zero;
        if (!IsActive)
            return false;

        float dt = Time.fixedDeltaTime;
        float travel = Mathf.Min(_speed * dt, _remaining);
        int mask = _walls.value;
        if (!IsDashing)
            mask |= 1 << _enemyLayer;

        GetCapsule(out Vector3 top, out Vector3 bottom);
        bool blocked = Physics.CapsuleCast(top, bottom, _capsule.radius,
            Direction, out RaycastHit hit, travel + Skin, mask, QueryTriggerInteraction.Ignore);
        if (blocked)
            travel = Mathf.Clamp(hit.distance - Skin, 0f, travel);

        if (travel <= 0.00001f)
        {
            Stop();
            return false;
        }

        _sampleStart = _body.position;
        _pendingStep = true;
        _remaining = blocked ? 0f : Mathf.Max(0f, _remaining - travel);
        velocity = Direction * (travel / dt);
        return true;
    }

    // Капсула Y, центр (0,0,0), масштаб корня и родителей (1,1,1).
    private void GetCapsule(out Vector3 top, out Vector3 bottom)
    {
        Vector3 axis = Vector3.up * Mathf.Max(0f, _capsule.height * 0.5f - _capsule.radius);
        top = _body.position + axis;
        bottom = _body.position - axis;
    }

    // Если следующих FixedUpdate в кадре нет, учитываем последний участок здесь.
    private void Update() => SampleCompletedStep();

    private void SampleCompletedStep()
    {
        if (!_pendingStep)
            return;

        _pendingStep = false;
        if (IsDashing)
            _sweep.Visit(_sampleStart, _body.position);

        if (_remaining <= 0.00001f)
            Stop();
    }

    private void Stop()
    {
        if (!IsActive)
            return;

        if (IsDashing)
        {
            gameObject.layer = _savedLayer;
            _dashReady = Time.time + _dashCooldown;
            _sweep.Clear();
        }
        else
        {
            _health.EndDodge();
            _rollReady = Time.time + _rollCooldown;
        }

        _pendingStep = false;
        IsActive = false;
        IsDashing = false;
        Ended?.Invoke();
    }
}
