using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
[RequireComponent(typeof(CharacterAnimator), typeof(CharacterAttack), typeof(CharacterState))]
public sealed class PlayerMover : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _speed = 7f;
    [SerializeField, Range(0f, 1f)] private float _attackMovementMultiplier = 0.55f;

    private CharacterController _controller;
    private PlayerInputReader _input;
    private CharacterAnimator _animator;
    private CharacterAttack _attack;
    private CharacterState _state;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _input = GetComponent<PlayerInputReader>();
        _animator = GetComponent<CharacterAnimator>();
        _attack = GetComponent<CharacterAttack>();
        _state = GetComponent<CharacterState>();
    }

    private void Update()
    {
        float speed = _attack.IsAttacking ? _speed * _attackMovementMultiplier : _speed;
        Vector3 input = _state.CanAct ? _input.Direction : Vector3.zero;
        _controller.Move(input * speed * Time.deltaTime);
        _animator.SetMovement(_controller.velocity, _speed);
    }
}