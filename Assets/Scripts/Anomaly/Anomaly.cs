using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemySpawner))]
public sealed class Anomaly : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoxCollider _ground;
    [SerializeField] private AnomalyCell _cellPrefab;

    [Header("Visual")]
    [SerializeField] private AnomalySurface _surface;
    [SerializeField] private WorldVfx _vfx;

    [Header("Pool")]
    [SerializeField] private Transform _cellContainer;

    [Header("Growth")]
    [SerializeField, Min(0.1f)] private float _growthInterval = 2f;

    [Header("Additional Origins")]
    [SerializeField]
    private Transform[] _additionalOrigins =
        new Transform[0];

    private readonly Dictionary<Vector2Int, AnomalyCell> _cells = new();

    private readonly List<Vector2Int> _expiredCells = new();

    private PrefabPool<AnomalyCell> _pool;
    private EnemySpawner _enemySpawner;
    private AnomalyGrowth _growth;

    private float _elapsedTime;
    private bool _isSuppressed;

    private void Start()
    {
        _enemySpawner = GetComponent<EnemySpawner>();
        _surface.Initialize(_ground.bounds);
        _growth = new AnomalyGrowth(_ground.bounds);

        _pool = new PrefabPool<AnomalyCell>(
            _cellPrefab,
            _cellContainer,
            32,
            512);

        CreateCell(WorldToCell(transform.position));

        foreach (Transform origin in _additionalOrigins)
        {
            if (origin != null)
                CreateCell(WorldToCell(origin.position));
        }
    }

    private void Update()
    {
        if (_isSuppressed)
            return;

        UpdateCells();

        RemoveExpiredCells();

        UpdateGrowth();
    }

    public bool TrySealCell(Vector3 worldPosition)
    {
        Vector2Int coordinates = WorldToCell(worldPosition);

        if (_cells.TryGetValue(coordinates, out AnomalyCell cell))
            return cell.TrySeal();

        return false;
    }

    private void UpdateCells()
    {
        foreach (var pair in _cells)
        {
            AnomalyCell cell = pair.Value;

            bool shouldSpawn = cell.Tick(Time.deltaTime);

            if (shouldSpawn)
                _enemySpawner.TrySpawn(cell.transform.position);

            if (cell.IsExpired)
                _expiredCells.Add(pair.Key);
        }
    }

    private void RemoveExpiredCells()
    {
        foreach (Vector2Int position in _expiredCells)
        {
            AnomalyCell cell = _cells[position];

            _cells.Remove(position);

            _pool.Release(cell);
        }

        _expiredCells.Clear();
    }

    private void UpdateGrowth()
    {
        _elapsedTime += Time.deltaTime;

        if (_elapsedTime < _growthInterval)
            return;

        _elapsedTime -= _growthInterval;

        if (_growth.TryGetNextCell(_cells, out Vector2Int position))
            CreateCell(position);
    }

    private void CreateCell(Vector2Int coordinates)
    {
        if (_growth.IsInside(coordinates) == false)
            return;

        if (_cells.ContainsKey(coordinates))
            return;

        Vector3 position = new Vector3(
            coordinates.x,
            _ground.bounds.max.y,
            coordinates.y);

        AnomalyCell cell = _pool.GetInactive(position);

        cell.Initialize(_surface, _vfx);

        _cells.Add(coordinates, cell);

        cell.gameObject.SetActive(true);
    }

    private Vector2Int WorldToCell(Vector3 position)
    {
        return new Vector2Int(
            Mathf.RoundToInt(position.x),
            Mathf.RoundToInt(position.z));
    }

    [ContextMenu("Suppress")]
    public void Suppress()
    {
        _isSuppressed = true;
    }

    [ContextMenu("Resume")]
    public void Resume()
    {
        _isSuppressed = false;
    }
}