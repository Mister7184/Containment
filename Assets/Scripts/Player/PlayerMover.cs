using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider), typeof(PlayerInputReader))]
[RequireComponent(typeof(CharacterAnimator), typeof(CharacterAttack), typeof(CharacterState))]
[RequireComponent(typeof(PlayerAim), typeof(PlayerMobility))]
public sealed class PlayerMover : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float _speed = 7f;
    [SerializeField, Min(1f)] private float _sprintMultiplier = 1.4f;
    [SerializeField, Range(0f, 1f)] private float _attackMovementMultiplier = 0.55f;

    [SerializeField, Min(1f)] private float _acceleration = 62f;
    [SerializeField, Min(0.1f)] private float _separationLimit = 2f;

    private PlayerMobility _mobility;
    private bool _lastStepWasSpecial;
    private Rigidbody _body;
    private PlayerInputReader _input;
    private PlayerAim _aim;
    private CharacterAnimator _animator;
    private CharacterAttack _attack;
    private CharacterState _state;

    private void Awake()
    {
        _mobility = GetComponent<PlayerMobility>();
        _body = GetComponent<Rigidbody>();
        _body.maxDepenetrationVelocity = _separationLimit;
        _input = GetComponent<PlayerInputReader>();
        _aim = GetComponent<PlayerAim>();
        _animator = GetComponent<CharacterAnimator>();
        _attack = GetComponent<CharacterAttack>();
        _state = GetComponent<CharacterState>();

        _body.useGravity = false;
        _body.constraints = RigidbodyConstraints.FreezePositionY |
                            RigidbodyConstraints.FreezeRotation;
    }

    private void FixedUpdate()
    {
        Vector3 actual = _body.velocity;
        actual.y = 0f;
        if (_mobility.TryStep(out Vector3 special))
        {
            _lastStepWasSpecial = true;
            _body.AddForce(special - actual, ForceMode.VelocityChange);
            return;
        }

        float speed = _speed;
        if (_input.SprintHeld)
            speed *= _sprintMultiplier;
        if (_attack.IsAttacking)
            speed *= _attackMovementMultiplier;

        Vector3 desired = _state.CanAct ? _input.Direction * speed : Vector3.zero;
        Vector3 start = _lastStepWasSpecial ? Vector3.zero : actual;
        _lastStepWasSpecial = false;
        Vector3 next = Vector3.MoveTowards(start, desired, _acceleration * Time.fixedDeltaTime);
        _body.AddForce(next - actual, ForceMode.VelocityChange);
    }

    private void Update()
    {
        Vector3 velocity = _state.CanAct && !_mobility.IsActive && !_lastStepWasSpecial
            ? _body.velocity : Vector3.zero;
        _animator.SetMovement(_aim.ToLocalVelocity(velocity), _speed);
    }
}