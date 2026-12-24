using UnityEngine;

// Только на дочернем объекте модели с Animator. Никаких физических тел на нём.
[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public sealed class AttackRootMotion : MonoBehaviour
{
    private const string MeleeTag = "Melee";
    [SerializeField] private bool _useAttackMotion = true;
    [SerializeField, Min(0f)] private float _maxOffset = 0.25f;
    [SerializeField, Min(0f)] private float _returnTime = 0.06f;

    private Animator _animator;
    private Vector3 _homePosition;
    private Quaternion _homeRotation;
    private float _returnLeft;
    private int _swing;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _homePosition = transform.localPosition;
        _homeRotation = transform.localRotation;
    }

    private void OnAnimatorMove()
    {
        AnimatorStateInfo state = _animator.IsInTransition(0)
            ? _animator.GetNextAnimatorStateInfo(0)
            : _animator.GetCurrentAnimatorStateInfo(0);

        if (_useAttackMotion && state.IsTag(MeleeTag))
        {
            // Каждая фаза комбо начинается со своего исходного корня.
            if (_swing != state.fullPathHash)
            {
                _swing = state.fullPathHash;
                transform.localPosition = _homePosition;
                transform.localRotation = _homeRotation;
            }
            _animator.ApplyBuiltinRootMotion();
            Vector3 offset = transform.localPosition - _homePosition;
            transform.localPosition = _homePosition + Vector3.ClampMagnitude(offset, _maxOffset);
            _returnLeft = _returnTime;
            return;
        }

        // Во время бега, рывка и переката корневую дельту отбрасываем.
        _swing = 0;
        float t = _returnLeft > 0f ? Mathf.Clamp01(Time.deltaTime / _returnLeft) : 1f;
        transform.localPosition = Vector3.Lerp(transform.localPosition, _homePosition, t);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, _homeRotation, t);
        _returnLeft = Mathf.Max(0f, _returnLeft - Time.deltaTime);
    }

    private void OnDisable()
    {
        _swing = 0;
        _returnLeft = 0f;
        transform.localPosition = _homePosition;
        transform.localRotation = _homeRotation;
    }
}
