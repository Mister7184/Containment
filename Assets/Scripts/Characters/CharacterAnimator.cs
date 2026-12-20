using UnityEngine;

[RequireComponent(typeof(CharacterState), typeof(CharacterAttack))]
public sealed class CharacterAnimator : MonoBehaviour
{
    private const string SpeedParameter = "Speed";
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
        velocity.y = 0f;

        float speed = maxSpeed > 0f
            ? Mathf.Clamp01(velocity.magnitude / maxSpeed)
            : 0f;

        if (IsReady)
        {
            _animator.SetFloat(
                SpeedHash,
                speed,
                _blendTime,
                Time.deltaTime);
        }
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
        float rate = clip != null && duration > 0f
            ? clip.length / duration
            : 1f;

        _animator.SetFloat(parameter, rate);
    }
}