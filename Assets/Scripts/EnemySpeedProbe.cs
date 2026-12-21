using UnityEngine;

// Временная проверка. Добавь одному живому Enemy(Clone) в Play Mode.
[DefaultExecutionOrder(500)]
public sealed class EnemySpeedProbe : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    private EnemyMover _mover;
    private CharacterState _state;
    private CharacterAttack _attack;
    private Vector3 _start;
    private float _since;

    private void OnEnable()
    {
        _mover = GetComponent<EnemyMover>();
        _state = GetComponent<CharacterState>();
        _attack = GetComponent<CharacterAttack>();
        if (_animator == null)
            _animator = GetComponentInChildren<Animator>(true);

        _start = transform.position;
        _since = Time.time;
    }

    private void LateUpdate()
    {
        float elapsed = Time.time - _since;
        if (elapsed < 0.4f)
            return;

        if (_mover == null || _state == null || _attack == null ||
            _animator == null || !_animator.isInitialized)
        {
            Debug.LogWarning("Check Enemy root, Animator and controller.", this);
            enabled = false;
            return;
        }

        Vector3 delta = transform.position - _start;
        delta.y = 0f;
        Vector3 velocity = _mover.Velocity;
        velocity.y = 0f;
        float max = _mover.MaxSpeed;
        float raw = max > 0f ? Mathf.Clamp01(velocity.magnitude / max) : 0f;
        string clips = "";
        foreach (var info in _animator.GetCurrentAnimatorClipInfo(0))
            clips += $" {info.clip.name}={info.weight:F2}";

        Debug.Log($"{name} | rb={velocity.magnitude:F2} max={max:F2} " +
            $"travel={delta.magnitude / elapsed:F2} raw={raw:F3} " +
            $"Speed={_animator.GetFloat("Speed"):F3} " +
            $"curve={_animator.IsParameterControlledByCurve("Speed")} " +
            $"canAct={_state.CanAct} attack={_attack.IsAttacking} " +
            $"transition={_animator.IsInTransition(0)} clips:{clips}", this);

        _start = transform.position;
        _since = Time.time;
    }
}
