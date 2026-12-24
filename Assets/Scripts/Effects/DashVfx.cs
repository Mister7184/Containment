using UnityEngine;

[RequireComponent(typeof(PlayerMobility))]
public sealed class DashVfx : MonoBehaviour
{
    [SerializeField] private ParticleSystem _aura;
    [SerializeField] private TrailRenderer _trail;
    [SerializeField] private Color _color = new(0.24f, 1f, 0.88f, 0.7f);
    [SerializeField, Min(0.01f)] private float _width = 0.85f;
    [SerializeField, Min(0.01f)] private float _lifetime = 0.09f;
    [SerializeField, Min(0.01f)] private float _auraRadius = 0.43f;
    private PlayerMobility _mobility;

    private void Awake() => _mobility = GetComponent<PlayerMobility>();

    private void OnEnable()
    {
        _mobility.Started += StartEffect;
        _mobility.Ended += EndEffect;
        Clear();
    }

    private void OnDisable()
    {
        _mobility.Started -= StartEffect;
        _mobility.Ended -= EndEffect;
        Clear();
    }

    private void StartEffect(bool dash, float duration)
    {
        if (!dash)
            return;
        Clear();
        if (_trail != null)
        {
            Color end = _color;
            end.a = 0f;
            _trail.startColor = _color;
            _trail.endColor = end;
            _trail.widthMultiplier = _width;
            _trail.time = _lifetime;
            _trail.emitting = true;
        }
        if (_aura != null)
        {
            var main = _aura.main;
            main.startColor = _color;
            var shape = _aura.shape;
            shape.radius = _auraRadius;
            _aura.Play(true);
        }
    }

    private void EndEffect()
    {
        if (_trail != null)
            _trail.emitting = false;
        if (_aura != null)
            _aura.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private void Clear()
    {
        if (_trail != null)
        {
            _trail.emitting = false;
            _trail.Clear();
        }
        if (_aura != null)
            _aura.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
