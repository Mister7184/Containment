using UnityEngine;

[DefaultExecutionOrder(-75)]
[RequireComponent(
    typeof(PlayerInputReader),
    typeof(CharacterController),
    typeof(CharacterState))]
public sealed class PlayerAim : MonoBehaviour
{
    [SerializeField] private ArenaCamera _camera;

    private PlayerInputReader _input;
    private CharacterController _controller;
    private CharacterState _state;

    private void Awake()
    {
        _input = GetComponent<PlayerInputReader>();
        _controller = GetComponent<CharacterController>();
        _state = GetComponent<CharacterState>();
    }

    private void LateUpdate()
    {
        if (!_state.IsAlive || !_input.isActiveAndEnabled)
            return;

        Ray ray = _camera.PanAndGetRay(_input.Pointer);

        Vector3 feet = transform.position;

        feet.y = _controller.bounds.min.y;

        Plane floor = new Plane(Vector3.up, feet);

        if (!floor.Raycast(ray, out float distance))
            return;

        Vector3 direction = ray.GetPoint(distance) - feet;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(
                direction,
                Vector3.up);
        }
    }
}