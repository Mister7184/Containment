using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Knockback))]
public sealed class EnemyMover : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _speed = 3.5f;
    [SerializeField, Min(0f)] private float _acceleration = 24f;
    [SerializeField, Min(0f)] private float _braking = 35f;

    private Rigidbody _body;
    private Knockback _knockback;
    private Vector3 _desiredVelocity;

    public Vector3 Velocity => _body.velocity;
    public float MaxSpeed => _speed;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
        _knockback = GetComponent<Knockback>();
    }

    private void OnEnable()
    {
        _body.velocity = Vector3.zero;
        _body.angularVelocity = Vector3.zero;
        _desiredVelocity = Vector3.zero;
    }

    public void Steer(Vector3 direction)
    {
        direction.y = 0f;
        _desiredVelocity = direction.normalized * _speed;
    }

    private void FixedUpdate()
    {
        if (_knockback.IsActive)
            return;

        float rate = _desiredVelocity.sqrMagnitude > 0f ? _acceleration : _braking;
        Vector3 delta = _desiredVelocity - _body.velocity;
        delta.y = 0f;
        _body.AddForce(Vector3.ClampMagnitude(delta, rate * Time.fixedDeltaTime),
            ForceMode.VelocityChange);
    }
}