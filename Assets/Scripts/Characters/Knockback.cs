using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Health))]
public sealed class Knockback : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _knockbackSpeed = 4f;
    [SerializeField, Min(0f)] private float _knockbackDuration = 0.14f;

    private Rigidbody _body;
    private Health _health;
    private float _until;

    public bool IsActive => Time.time < _until;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        _until = 0f;
        _health.Damaged += Push;
    }

    private void OnDisable()
    {
        _health.Damaged -= Push;
        _until = 0f;
    }

    private void Push(Vector3 source)
    {
        if (_knockbackSpeed <= 0f)
            return;

        Vector3 direction = _body.position - source;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f)
            return;

        Vector3 delta = direction.normalized * _knockbackSpeed - _body.velocity;
        delta.y = 0f;
        _body.AddForce(delta, ForceMode.VelocityChange);
        _until = Time.time + _knockbackDuration;
    }
}