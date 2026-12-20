using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(PlayerInputReader), typeof(PlayerAim), typeof(CharacterAttack))]
public sealed class PlayerAttack : MonoBehaviour
{
    private const int InitialCapacity = 64;

    [SerializeField] private LayerMask _targets;

    private Collider[] _hits = new Collider[InitialCapacity];
    private readonly HashSet<Health> _seen = new(InitialCapacity);
    private PlayerInputReader _input;
    private CharacterAttack _attack;

    private void Awake()
    {
        _input = GetComponent<PlayerInputReader>();
        _attack = GetComponent<CharacterAttack>();
        if (_targets.value == 0)
            Debug.LogError("PlayerAttack: select Enemy and Anomaly in Targets.", this);
    }

    private void Update()
    {
        if (_input.AttackPressed)
        {
            _attack.TryStartAttack();
            Debug.Log("Есть");
        }
    }

    private void LateUpdate()
    {
        if (!_attack.TryConsumeImpact(out Strike strike))
            return;

        // Учитываем в том числе объекты, перемещённые пулом в этом кадре.
        Physics.SyncTransforms();
        int count = Query(strike);
        for (int i = 0; i < count; i++)
        {
            Collider hit = _hits[i];
            _hits[i] = null;
            if (hit == null || !hit.gameObject.activeInHierarchy)
                continue;

            Health target = hit.GetComponentInParent<Health>();
            if (target == null || target.transform == transform || !_seen.Add(target))
                continue;

            strike.TryHit(target);
        }
        _seen.Clear();
    }

    private int Query(Strike strike)
    {
        while (true)
        {
            int count = Physics.OverlapSphereNonAlloc(
                strike.Center, strike.Radius, _hits, _targets, QueryTriggerInteraction.Collide);

            if (count < _hits.Length)
                return count;

            // Запрос не сообщает, сколько целей не поместилось.
            System.Array.Resize(ref _hits, _hits.Length * 2);
        }
    }
}