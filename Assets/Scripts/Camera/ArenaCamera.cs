using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class ArenaCamera : MonoBehaviour
{
    private const float FarPitch = 60f;
    private const float NearPitch = 28f;
    private const float VerticalFov = 40f;
    private const float Headroom = 2.2f;
    private const float ZoomStep = 0.12f;

    [SerializeField] private BoxCollider _ground;
    [SerializeField, Min(3f)] private float _nearDistance = 7.5f;
    [SerializeField, Min(0f)] private float _maxPan = 1.2f;
    [SerializeField, Min(0.01f)] private float _smoothTime = 0.15f;

    private Camera _camera;
    private float _targetZoom;
    private float _zoom;
    private float _zoomVelocity;
    private Vector3 _pan;
    private Vector3 _panVelocity;

    public float FloorY => _ground.bounds.max.y;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        _camera.orthographic = false;
        _camera.fieldOfView = VerticalFov;
    }

    // PlayerAim вызывает один раз за кадр до чтения направления удара.
    public Ray PanAndGetRay(Vector3 pointer, Vector3 player, float scroll)
    {
        _targetZoom = Mathf.Clamp01(_targetZoom + scroll * ZoomStep);
        _zoom = Mathf.SmoothDamp(_zoom, _targetZoom, ref _zoomVelocity, _smoothTime);
        float t = Mathf.SmoothStep(0f, 1f, _zoom);
        Bounds bounds = _ground.bounds;
        Vector3 center = bounds.center;
        center.y = bounds.max.y;
        player.y = center.y + 0.75f;

        Vector3 uv = _camera.ScreenToViewportPoint(pointer);
        Vector3 offset = new Vector3(2f * uv.x - 1f, 0f, 2f * uv.y - 1f);
        Vector3 wanted = Vector3.ClampMagnitude(offset, 1f) * _maxPan;
        _pan = Vector3.SmoothDamp(_pan, wanted, ref _panVelocity, _smoothTime);
        Vector3 focus = Vector3.Lerp(center, player, t) + _pan * (1f - 0.6f * t);

        float distance = Mathf.Lerp(FitDistance(bounds), _nearDistance, t);
        float pitch = Mathf.Lerp(FarPitch, NearPitch, t);
        Quaternion rotation = Quaternion.Euler(pitch, 0f, 0f);
        transform.SetPositionAndRotation(focus - rotation * Vector3.forward * distance, rotation);
        return _camera.ScreenPointToRay(pointer);
    }

    private float FitDistance(Bounds bounds)
    {
        float pitch = FarPitch * Mathf.Deg2Rad;
        float tan = Mathf.Tan(VerticalFov * 0.5f * Mathf.Deg2Rad);
        float halfX = bounds.extents.x + _maxPan;
        float halfZ = bounds.extents.z + _maxPan;
        float sin = Mathf.Sin(pitch);
        float cos = Mathf.Cos(pitch);
        float width = halfX / (tan * _camera.aspect) + halfZ * cos + Headroom * sin;
        float bottom = halfZ * (sin / tan + cos);
        float top = halfZ * (sin / tan - cos) + Headroom * (cos / tan + sin);
        return Mathf.Max(_nearDistance, Mathf.Max(width, Mathf.Max(bottom, top))) + 1f;
    }
}