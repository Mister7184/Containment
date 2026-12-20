using UnityEngine;

[DefaultExecutionOrder(150)]
[RequireComponent(typeof(CharacterAttack), typeof(CharacterState))]
public sealed class CombatView : MonoBehaviour
{
    [SerializeField] private ParticleSystem _hitEffect;
    [SerializeField] private ParticleSystem _impactEffect;
    [SerializeField] private MeshRenderer _attackArea;
    [SerializeField] private Material _readyMaterial;
    [SerializeField] private Material _windupMaterial;
    [SerializeField] private Material _impactMaterial;
    [SerializeField] private Material _cooldownMaterial;
    [SerializeField, Min(0f)] private float _flashDuration = 0.1f;

    private CharacterAttack _attack;
    private CharacterState _state;
    private Vector3 _contact;
    private float _flashUntil;

    private void Awake()
    {
        _attack = GetComponent<CharacterAttack>();
        _state = GetComponent<CharacterState>();
    }

    private void OnEnable()
    {
        _flashUntil = 0f;
        _attack.Impacted += ShowImpact;
        _state.Hit += ShowHit;
    }

    private void OnDisable()
    {
        _attack.Impacted -= ShowImpact;
        _state.Hit -= ShowHit;
        if (_hitEffect != null)
            _hitEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (_attackArea != null)
            _attackArea.enabled = false;
        if (_impactEffect != null)
            _impactEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void ShowHit(float duration)
    {
        if (_hitEffect == null)
            return;

        _hitEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        _hitEffect.Play(true);
    }

    private void ShowImpact(Vector3 center)
    {
        _contact = center;
        _flashUntil = Time.time + _flashDuration;
        if (_impactEffect == null)
            return;

        MoveXZ(_impactEffect.transform, center);
        _impactEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        _impactEffect.Play(true);
    }

    private void LateUpdate()
    {
        if (_attackArea == null)
            return;

        _attackArea.enabled = _state.IsAlive;
        if (!_state.IsAlive)
            return;

        bool flash = Time.time < _flashUntil;
        Transform area = _attackArea.transform;
        float diameter = _attack.Radius * 2f;
        Vector3 scale = area.localScale;
        if (scale.x != diameter || scale.z != diameter)
            area.localScale = new Vector3(diameter, scale.y, diameter);

        MoveXZ(area, flash ? _contact : _attack.Center);
        Material material = flash ? _impactMaterial :
            _attack.Pending ? _windupMaterial :
            _attack.CanAttack ? _readyMaterial : _cooldownMaterial;

        if (_attackArea.sharedMaterial != material)
            _attackArea.sharedMaterial = material;
    }

    private static void MoveXZ(Transform target, Vector3 point)
    {
        point.y = target.position.y;
        target.position = point;
    }
}