using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(PlayerInputReader), typeof(PlayerAim), typeof(CharacterAttack))]
[RequireComponent(typeof(PlayerMobility), typeof(CharacterState))]
public sealed class PlayerAttack : MonoBehaviour
{
    [SerializeField] private LayerMask _targets;
    [Header("Combo")]
    [SerializeField, Range(0f, 1f)] private float _bufferFrom = 0.40f;
    [SerializeField, Min(0f)] private float _grace = 0.14f;
    [SerializeField, Min(0.05f)] private float _secondDuration = 0.36f;
    [SerializeField, Range(0f, 1f)] private float _secondContact = 0.36f;
    [SerializeField, Min(0.05f)] private float _thirdDuration = 0.48f;
    [SerializeField, Range(0f, 1f)] private float _thirdContact = 0.42f;
    [SerializeField, Range(0f, 1f)] private float _lightPush = 0.22f;

    private Collider[] _hits = new Collider[32];
    private readonly HashSet<Health> _seen = new();
    private PlayerInputReader _input;
    private PlayerAim _aim;
    private CharacterAttack _attack;
    private CharacterState _state;
    private PlayerMobility _mobility;
    private bool _queued;

    private void Awake()
    {
        _input = GetComponent<PlayerInputReader>();
        _aim = GetComponent<PlayerAim>();
        _attack = GetComponent<CharacterAttack>();
        _state = GetComponent<CharacterState>();
        _mobility = GetComponent<PlayerMobility>();
        if (_targets.value == 0)
            Debug.LogError("PlayerAttack: select Enemy and AnomalyCell in Targets.", this);
    }

    private void OnEnable() => _state.Interrupted += Interrupt;

    private void OnDisable()
    {
        _state.Interrupted -= Interrupt;
        Interrupt();
    }

    private void Interrupt()
    {
        _queued = false;
        if (_attack.Step > 0)
            _attack.EndSeries(Time.time);
    }

    private void Update()
    {
        if (!_state.CanAct || _mobility.IsActive || Time.timeScale <= 0f)
            return;

        int step = _attack.Step;
        if (_attack.IsAttacking)
        {
            if (step > 0 && step < 3 && _input.AttackPressed &&
                _attack.Progress >= _bufferFrom)
                _queued = true;
            return;
        }

        // При длинном кадре отсчитываем откат от конца окна, без лишнего кадра.
        if (step == 3 || (step > 0 && !_queued && Time.time > _attack.EndsAt + _grace))
        {
            _attack.EndSeries(_attack.EndsAt + (step == 3 ? 0f : _grace));
            step = 0;
            _queued = false;
        }

        // В промежутке между ударами манёвр приоритетнее сохранённого клика.
        if (_input.RollPressed && _mobility.TryRoll(_input.Direction, _aim.Forward))
        {
            Interrupt();
            return;
        }
        if (_input.DashPressed && _mobility.TryDash(_aim.Forward))
        {
            Interrupt();
            return;
        }

        if (!_queued && !_input.AttackPressed)
            return;

        _queued = false;
        if (step == 0)
            _attack.TryStartFirst();
        else if (step == 1)
            _attack.TryStartNext(2, _secondDuration, _secondContact);
        else if (step == 2)
            _attack.TryStartNext(3, _thirdDuration, _thirdContact);
    }

    private void LateUpdate()
    {
        if (!_attack.TryConsumeImpact(out Strike strike))
            return;

        Physics.SyncTransforms();
        _seen.Clear();
        int count = Query(strike);
        float push = _attack.Step == 3 ? 1f : _lightPush;
        for (int i = 0; i < count; i++)
        {
            Collider hit = _hits[i];
            _hits[i] = null;
            if (hit == null || !hit.gameObject.activeInHierarchy)
                continue;

            Health target = hit.GetComponentInParent<Health>();
            if (target == null || target.transform == transform || !_seen.Add(target))
                continue;

            Vector3 away = target.Position - transform.position;
            if (strike.TryHit(target) && target.IsAlive &&
                target.TryGetComponent(out Knockback knockback))
                knockback.Push(away, push);
        }
        _seen.Clear();
    }

    private int Query(Strike strike)
    {
        while (true)
        {
            int count = Physics.OverlapSphereNonAlloc(
                strike.Center, strike.Radius, _hits, _targets, QueryTriggerInteraction.Collide);
            if (count < _hits.Length)
                return count;

            System.Array.Resize(ref _hits, _hits.Length * 2);
        }
    }
}