using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(PlayerInputReader), typeof(CharacterState), typeof(PlayerMobility))]
public sealed class PlayerSealer : MonoBehaviour
{
    [SerializeField] private Anomaly _anomaly;
    private PlayerInputReader _input;
    private CharacterState _state;

    private PlayerMobility _mobility;

    private void Awake()
    {
        _mobility = GetComponent<PlayerMobility>();
        _input = GetComponent<PlayerInputReader>();
        _state = GetComponent<CharacterState>();
    }

    private void LateUpdate()
    {
        if (_input.SealPressed && _state.CanAct && !_mobility.IsActive)
            _anomaly.TrySealCell(transform.position);
    }
}