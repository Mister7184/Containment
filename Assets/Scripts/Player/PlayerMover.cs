using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider), typeof(PlayerInputReader))]
[RequireComponent(typeof(CharacterAnimator), typeof(CharacterAttack), typeof(CharacterState))]
[RequireComponent(typeof(PlayerAim))]
public sealed class PlayerMover : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float _speed = 7f;
    [SerializeField, Min(1f)] private float _sprintMultiplier = 1.4f;
    [SerializeField, Range(0f, 1f)] private float _attackMovementMultiplier = 0.55f;

    private Rigidbody _body;
    private PlayerInputReader _input;
    private PlayerAim _aim;
    private CharacterAnimator _animator;
    private CharacterAttack _attack;
    private CharacterState _state;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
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
        float speed = _speed;
        if (_input.SprintHeld)
            speed *= _sprintMultiplier;
        if (_attack.IsAttacking)
            speed *= _attackMovementMultiplier;

        Vector3 desired = _state.CanAct ? _input.Direction * speed : Vector3.zero;
        Vector3 change = desired - _body.velocity;
        change.y = 0f;
        _body.AddForce(change, ForceMode.VelocityChange);
    }

    private void Update()
    {
        Vector3 velocity = _state.CanAct ? _body.velocity : Vector3.zero;
        _animator.SetMovement(_aim.ToLocalVelocity(velocity), _speed);
    }
}