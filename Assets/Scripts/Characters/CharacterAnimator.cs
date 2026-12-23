using UnityEngine;

[RequireComponent(typeof(CharacterState), typeof(CharacterAttack))]
public sealed class CharacterAnimator : MonoBehaviour
{
    private const string SpeedParameter = "Speed";
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveZHash = Animator.StringToHash("MoveZ");
    private static readonly int GaitRateHash = Animator.StringToHash("GaitRate");

    private const string AttackParameter = "Attack";
    private const string HitParameter = "Hit";

    private const string AttackRateParameter = "AttackRate";
    private const string HitRateParameter = "HitRate";

    private static readonly int SpeedHash =
        Animator.StringToHash(SpeedParameter);

    private static readonly int AttackHash =
        Animator.StringToHash(AttackParameter);

    private static readonly int HitHash =
        Animator.StringToHash(HitParameter);

    private static readonly int AttackRateHash =
        Animator.StringToHash(AttackRateParameter);

    private static readonly int HitRateHash =
        Animator.StringToHash(HitRateParameter);

    [Header("References")]
    [SerializeField] private Animator _animator;

    [Header("Animation Clips")]
    [SerializeField] private AnimationClip _attackClip;
    [SerializeField] private AnimationClip _hitClip;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float _blendTime = 0.08f;

    [SerializeField] private bool _directional;

    private CharacterAttack _attack;
    private CharacterState _state;

    private void Awake()
    {
        _attack = GetComponent<CharacterAttack>();
        _state = GetComponent<CharacterState>();
    }

    private bool IsReady =>
        _animator != null &&
        _animator.runtimeAnimatorController != null &&
        _animator.isActiveAndEnabled;

    private void OnEnable()
    {
        _attack.Started += PlayAttack;
        _state.Hit += PlayHit;

        if (IsReady == false)
            return;

        _animator.ResetTrigger(AttackHash);
        _animator.ResetTrigger(HitHash);

        _animator.SetFloat(SpeedHash, 0f);
        if (_directional)
        {
            _animator.SetFloat(MoveXHash, 0f);
            _animator.SetFloat(MoveZHash, 0f);
            _animator.SetFloat(GaitRateHash, 1f);
        }
        _animator.SetFloat(AttackRateHash, 1f);
        _animator.SetFloat(HitRateHash, 1f);
    }

    private void OnDisable()
    {
        _attack.Started -= PlayAttack;
        _state.Hit -= PlayHit;
    }

    public void SetMovement(Vector3 velocity, float maxSpeed)
    {
        if (!IsReady)
            return;

        _animator.applyRootMotion = false;

        velocity.y = 0f;
        Vector3 relative = maxSpeed > 0f ? velocity / maxSpeed : Vector3.zero;
        float speed = relative.magnitude;
        SetBlended(SpeedHash, Mathf.Clamp01(speed));

        if (!_directional)
            return;

        // Игрок передаёт скорость в локальных координатах узла Visual.
        Vector3 direction = Vector3.ClampMagnitude(relative, 1f);
        SetBlended(MoveXHash, direction.x);
        SetBlended(MoveZHash, direction.z);
        SetBlended(GaitRateHash, Mathf.Clamp(speed, 1f, 1.6f));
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
        if (IsReady == false)
            return;

        SetPlaybackRate(AttackRateHash, _attackClip, duration);

        _animator.ResetTrigger(HitHash);
        _animator.SetTrigger(AttackHash);
    }

    private void PlayHit(float duration)
    {
        if (IsReady == false)
            return;

        SetPlaybackRate(HitRateHash, _hitClip, duration);

        _animator.ResetTrigger(AttackHash);
        _animator.SetTrigger(HitHash);
    }

    private void SetPlaybackRate(
        int parameter,
        AnimationClip clip,
        float duration)
    {
        _animator.applyRootMotion = true;

        float rate = clip != null && duration > 0f
            ? clip.length / duration
            : 1f;

        _animator.SetFloat(parameter, rate);
    }
}