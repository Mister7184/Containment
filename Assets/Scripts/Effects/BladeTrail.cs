using UnityEngine;

[RequireComponent(typeof(CharacterAttack), typeof(CharacterState))]
public sealed class BladeTrail : MonoBehaviour
{
    [SerializeField] private TrailRenderer _trail;
    [SerializeField, Range(0f, 1f)] private float _before = 0.16f;
    [SerializeField, Range(0f, 1f)] private float _after = 0.20f;

    private CharacterAttack _attack;
    private CharacterState _state;

    private void Awake()
    {
        _attack = GetComponent<CharacterAttack>();
        _state = GetComponent<CharacterState>();
    }

    private void OnEnable()
    {
        _attack.Started += OnStarted;
        _state.Interrupted += ResetTrail;
        ResetTrail();
    }

    private void OnDisable()
    {
        _attack.Started -= OnStarted;
        _state.Interrupted -= ResetTrail;
        ResetTrail();
    }

    private void OnStarted(float duration) => ResetTrail();

    private void LateUpdate()
    {
        float offset = _attack.Progress - _attack.ImpactPoint;
        _trail.emitting = _attack.isActiveAndEnabled && _attack.IsAttacking &&
                          offset >= -_before && offset <= _after;
    }

    private void ResetTrail()
    {
        _trail.emitting = false;
        _trail.Clear();
    }
}