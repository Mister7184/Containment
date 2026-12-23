using UnityEngine;

[DefaultExecutionOrder(-75)]
[RequireComponent(typeof(PlayerInputReader), typeof(CharacterState), typeof(CharacterAttack))]
public sealed class PlayerAim : MonoBehaviour
{
    [SerializeField] private ArenaCamera _camera;
    [SerializeField] private Transform _visual;
    [SerializeField] private bool _lockDuringAttack = true;

    private PlayerInputReader _input;
    private CharacterState _state;
    private CharacterAttack _attack;

    private void Awake()
    {
        _input = GetComponent<PlayerInputReader>();
        _state = GetComponent<CharacterState>();
        _attack = GetComponent<CharacterAttack>();
    }

    public Vector3 ToLocalVelocity(Vector3 worldVelocity) =>
        _visual.InverseTransformDirection(worldVelocity);

    private void Update()
    {
        if (!_state.IsAlive || !_input.isActiveAndEnabled)
            return;

        Ray ray = _camera.PanAndGetRay(_input.Pointer, transform.position, _input.Scroll);
        if (!_state.CanAct || (_lockDuringAttack && _attack.IsAttacking))
            return;

        Plane floor = new Plane(Vector3.up, new Vector3(0f, _camera.FloorY, 0f));
        if (floor.Raycast(ray, out float distance))
        {
            Vector3 direction = ray.GetPoint(distance) - transform.position;
            direction.y = 0f;
            // У указателя прямо под ногами сохраняем последний курс.
            if (direction.sqrMagnitude > 0.01f)
                _visual.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        _attack.SetDirection(_visual.forward);
    }
}