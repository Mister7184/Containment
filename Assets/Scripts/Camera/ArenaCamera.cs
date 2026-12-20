using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class ArenaCamera : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _maxPan = 1.2f;
    [SerializeField, Min(0.01f)] private float _smoothTime = 0.15f;

    private Camera _camera;

    private Vector3 _home;
    private Vector3 _velocity;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        _home = transform.position;
    }

    public Ray PanAndGetRay(Vector3 pointer)
    {
        Vector3 uv = _camera.ScreenToViewportPoint(pointer);

        Vector2 offset = Vector2.ClampMagnitude(
            new Vector2(uv.x * 2f - 1f, uv.y * 2f - 1f),
            1f);

        Vector3 right = Vector3.ProjectOnPlane(
            transform.right,
            Vector3.up).normalized;

        Vector3 forward = Vector3.Cross(right, Vector3.up);

        Vector3 target = _home +
            (right * offset.x + forward * offset.y) * _maxPan;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            target,
            ref _velocity,
            _smoothTime);

        return _camera.ScreenPointToRay(pointer);
    }
}