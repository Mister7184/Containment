using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private Health _player;
    [SerializeField] private Transform _container;
    [SerializeField] private WorldVfx _vfx;

    [Header("Settings")]
    [SerializeField, Min(1)] private int _maxEnemies = 30;

    [SerializeField, Min(0f)]
    private float _minSpawnDistance = 2f;

    [SerializeField, Min(0f)]
    private float _enemySpacing = 0.85f;

    [SerializeField] private float _spawnHeight = 1f;

    private readonly List<Enemy> _enemies = new();

    private PrefabPool<Enemy> _pool;

    private void Awake()
    {
        _pool = new PrefabPool<Enemy>(
            _enemyPrefab,
            _container,
            16,
            _maxEnemies);
    }

    public bool TrySpawn(Vector3 position)
    {
        if (_player.IsAlive == false)
            return false;

        if (_enemies.Count >= _maxEnemies)
            return false;

        position.y += _spawnHeight;

        if (IsPositionAvailable(position) == false)
            return false;

        Enemy enemy = _pool.GetInactive(position);

        enemy.Initialize(_player, Despawn);

        _enemies.Add(enemy);

        enemy.gameObject.SetActive(true);

        _vfx.Ring(
            position + Vector3.up * (0.1f - _spawnHeight),
            Color.red,
            18,
            0.25f,
            1.8f,
            0.22f,
            0.07f);

        return true;
    }

    private void Despawn(Enemy enemy)
    {
        if (_enemies.Remove(enemy) == false)
            return;

        _vfx.Burst(
            enemy.transform.position,
            new Color(1f, 0.12f, 0.25f),
            24,
            4f,
            0.35f,
            0.12f);

        _pool.Release(enemy);
    }

    private bool IsPositionAvailable(Vector3 position)
    {
        Vector3 playerOffset = _player.Position - position;

        playerOffset.y = 0f;

        if (playerOffset.sqrMagnitude <
            _minSpawnDistance * _minSpawnDistance)
            return false;

        foreach (Enemy enemy in _enemies)
        {
            Vector3 offset =
                enemy.transform.position - position;

            offset.y = 0f;

            if (offset.sqrMagnitude <
                _enemySpacing * _enemySpacing)
                return false;
        }

        return true;
    }
}