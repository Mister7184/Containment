using UnityEngine;

// Запрос импульса. Менять скорость физического тела будет только EnemyMover.
[RequireComponent(typeof(Rigidbody))]
public sealed class Knockback : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _knockbackSpeed = 4f;
    [SerializeField, Min(0f)] private float _knockbackDuration = 0.14f;

    private Vector3 _velocity;
    private float _remaining;

    public bool IsActive => _remaining > 0f;

    public void Push(Vector3 direction, float factor)
    {
        direction.y = 0f;
        if (factor <= 0f || direction.sqrMagnitude < 0.0001f ||
            _knockbackSpeed <= 0f || _knockbackDuration <= 0f)
            return;

        _velocity = direction.normalized * (_knockbackSpeed * factor);
        _remaining = _knockbackDuration;
    }

    public Vector3 TakeStep(float dt)
    {
        float fraction = Mathf.Clamp01(_remaining / dt);
        _remaining = _remaining <= dt + 0.000001f ? 0f : _remaining - dt;
        return _velocity * fraction;
    }

    private void OnDisable()
    {
        _velocity = Vector3.zero;
        _remaining = 0f;
    }
}