using System.Collections.Generic;
using UnityEngine;

// Один экземпляр на героя. На GameObject этот класс добавлять не нужно.
public sealed class DashSweep
{
    private readonly HashSet<Health> _seen = new();
    private Collider[] _hits = new Collider[32];
    private int _enemies;
    private int _walls;
    private int _damage;
    private float _radius;
    private float _push;
    private Vector3 _forward;
    private Vector3 _right;

    public void Begin(int enemies, int walls, float radius, float push, int damage,
        Vector3 direction)
    {
        _seen.Clear();
        _enemies = enemies;
        _walls = walls;
        _radius = radius;
        _push = push;
        _damage = damage;
        _forward = direction;
        _right = Vector3.Cross(Vector3.up, direction);
    }

    public void Clear() => _seen.Clear();

    public void Visit(Vector3 from, Vector3 to)
    {
        int count;
        while (true)
        {
            count = Physics.OverlapCapsuleNonAlloc(from, to, _radius, _hits,
                _enemies, QueryTriggerInteraction.Collide);
            if (count < _hits.Length)
                break;

            System.Array.Resize(ref _hits, _hits.Length * 2);
        }

        Vector3 path = to - from;
        for (int i = 0; i < count; i++)
        {
            Collider hit = _hits[i];
            _hits[i] = null;
            if (hit == null || !hit.gameObject.activeInHierarchy)
                continue;

            Health target = hit.GetComponentInParent<Health>();
            if (target == null || !target.IsAlive || _seen.Contains(target) ||
                !target.TryGetComponent(out Enemy enemy))
                continue;

            Vector3 position = hit.attachedRigidbody != null
                ? hit.attachedRigidbody.position : enemy.transform.position;
            float t = path.sqrMagnitude > 0.000001f
                ? Mathf.Clamp01(Vector3.Dot(position - from, path) / path.sqrMagnitude) : 0f;
            Vector3 nearest = from + path * t;
            if (Physics.Linecast(nearest, position, _walls, QueryTriggerInteraction.Ignore))
                continue;

            _seen.Add(target);
            float side = Vector3.Dot(position - nearest, _right);
            float sign = Mathf.Abs(side) < 0.01f
                ? ((_seen.Count & 1) == 0 ? 1f : -1f) : Mathf.Sign(side);
            Vector3 push = _right * sign + _forward * 0.25f;
            if (target.TryTakeDamage(_damage, nearest) && target.IsAlive &&
                target.TryGetComponent(out Knockback knockback))
                knockback.Push(push, _push);
        }
    }
}
