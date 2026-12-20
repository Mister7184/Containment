using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(PlayerInputReader), typeof(CharacterState))]
public sealed class PlayerSealer : MonoBehaviour
{
    [SerializeField] private Anomaly _anomaly;
    private PlayerInputReader _input;
    private CharacterState _state;

    private void Awake()
    {
        _input = GetComponent<PlayerInputReader>();
        _state = GetComponent<CharacterState>();
    }

    private void LateUpdate()
    {
        if (_input.SealPressed && _state.CanAct)
            _anomaly.TrySealCell(transform.position);
    }
}