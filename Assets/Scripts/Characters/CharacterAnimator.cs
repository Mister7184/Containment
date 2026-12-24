using UnityEngine;

[DefaultExecutionOrder(110)]
[RequireComponent(typeof(CharacterState), typeof(CharacterAttack))]
public sealed class CharacterAnimator : MonoBehaviour
{
    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveZ = Animator.StringToHash("MoveZ");
    private static readonly int GaitRate = Animator.StringToHash("GaitRate");
    private static readonly int ActionRate = Animator.StringToHash("ActionRate");

    private static readonly int Locomotion = Animator.StringToHash("Base Layer.Locomotion");
    private static readonly int Attack = Animator.StringToHash("Base Layer.Attack");
    private static readonly int Attack2 = Animator.StringToHash("Base Layer.Attack2");
    private static readonly int Attack3 = Animator.StringToHash("Base Layer.Attack3");
    private static readonly int Hit = Animator.StringToHash("Base Layer.Hit");
    private static readonly int Roll = Animator.StringToHash("Base Layer.Roll");
    private static readonly int Dash = Animator.StringToHash("Base Layer.Dash");

    [SerializeField] private Animator _animator;
    [SerializeField] private AnimationClip _attackClip;
    [SerializeField] private AnimationClip _hitClip;
    [Header("Player only")]
    [SerializeField] private AnimationClip _secondClip;
    [SerializeField] private AnimationClip _thirdClip;
    [SerializeField] private AnimationClip _rollClip;
    [SerializeField] private AnimationClip _dashClip;
    [SerializeField] private bool _directional;
    [Header("Smoothing")]
    [SerializeField, Min(0f)] private float _blendTime = 0.08f;
    [SerializeField, Min(0f)] private float _fade = 0.035f;

    private CharacterAttack _attack;
    private CharacterState _state;
    private PlayerMobility _mobility;
    private bool _inAction;

    private bool Ready => _animator != null && _animator.isActiveAndEnabled &&
                          _animator.runtimeAnimatorController != null;

    private void Awake()
    {
        _attack = GetComponent<CharacterAttack>();
        _state = GetComponent<CharacterState>();
        _mobility = GetComponent<PlayerMobility>();
    }

    private void OnEnable()
    {
        _attack.Started += PlayAttack;
        _state.Hit += PlayHit;
        if (_mobility != null)
            _mobility.Started += PlayMotion;

        _inAction = false;
        if (!Ready)
            return;

        _animator.SetFloat(Speed, 0f);
        _animator.SetFloat(ActionRate, 1f);
        if (_directional)
        {
            _animator.SetFloat(MoveX, 0f);
            _animator.SetFloat(MoveZ, 0f);
            _animator.SetFloat(GaitRate, 1f);
        }
    }

    private void OnDisable()
    {
        _attack.Started -= PlayAttack;
        _state.Hit -= PlayHit;
        if (_mobility != null)
            _mobility.Started -= PlayMotion;
    }

    private void Update()
    {
        // Между соседними ударами не возвращаемся в стойку на один кадр.
        if (!_inAction || !Ready || !_state.CanAct || _attack.IsAttacking ||
            (_mobility != null && _mobility.IsActive))
            return;

        _inAction = false;
        _animator.CrossFadeInFixedTime(Locomotion, _fade, 0, 0f);
    }

    public void SetMovement(Vector3 velocity, float maxSpeed)
    {
        if (!Ready)
            return;

        velocity.y = 0f;
        Vector3 relative = maxSpeed > 0f ? velocity / maxSpeed : Vector3.zero;
        float speed = relative.magnitude;
        SetBlended(Speed, Mathf.Clamp01(speed));
        if (!_directional)
            return;

        Vector3 direction = Vector3.ClampMagnitude(relative, 1f);
        SetBlended(MoveX, direction.x);
        SetBlended(MoveZ, direction.z);
        SetBlended(GaitRate, Mathf.Clamp(speed, 1f, 1.6f));
    }

    private void SetBlended(int id, float value)
    {
        if (_blendTime <= 0f)
            _animator.SetFloat(id, value);
        else
            _animator.SetFloat(id, value, _blendTime, Time.deltaTime);
    }

    private void PlayAttack(float duration)
    {
        switch (_attack.Step)
        {
            case 2: Play(Attack2, _secondClip, duration); break;
            case 3: Play(Attack3, _thirdClip, duration); break;
            default: Play(Attack, _attackClip, duration); break;
        }
    }

    private void PlayHit(float duration) => Play(Hit, _hitClip, duration);

    private void PlayMotion(bool dash, float duration)
    {
        if (dash)
            Play(Dash, _dashClip, duration);
        else
            Play(Roll, _rollClip, duration);
    }

    private void Play(int state, AnimationClip clip, float duration)
    {
        if (!Ready)
            return;
        if (!_animator.HasState(0, state))
        {
            Debug.LogError($"Missing Base Layer state, hash {state}.", this);
            return;
        }

        _inAction = true;
        float rate = clip != null && duration > 0f ? clip.length / duration : 1f;
        _animator.SetFloat(ActionRate, rate);
        _animator.CrossFadeInFixedTime(state, Mathf.Min(_fade, duration * 0.25f), 0, 0f);
    }
}