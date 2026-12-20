using System.Collections.Generic;
using UnityEngine;

public class AnomalyGrowth
{
    private readonly HashSet<Vector2Int> _frontier = new();

    private readonly Bounds _bounds;

    public AnomalyGrowth(Bounds bounds)
    {
        _bounds = bounds;
    }

    public bool TryGetNextCell(
        IReadOnlyDictionary<Vector2Int, AnomalyCell> cells,
        out Vector2Int position)
    {
        position = default;

        _frontier.Clear();

        foreach (var pair in cells)
        {
            if (pair.Value.IsAlive == false)
                continue;

            Vector2Int cell = pair.Key;

            TryAdd(cell + Vector2Int.up, cells);
            TryAdd(cell + Vector2Int.down, cells);
            TryAdd(cell + Vector2Int.left, cells);
            TryAdd(cell + Vector2Int.right, cells);
        }

        if (_frontier.Count == 0)
            return false;

        int index = Random.Range(0, _frontier.Count);

        foreach (Vector2Int candidate in _frontier)
        {
            if (index == 0)
            {
                position = candidate;
                return true;
            }

            index--;
        }

        return false;
    }

    public bool IsInside(Vector2Int cell)
    {
        Vector3 position = new Vector3(
            cell.x,
            _bounds.center.y,
            cell.y);

        return _bounds.Contains(position);
    }

    private void TryAdd(
        Vector2Int position,
        IReadOnlyDictionary<Vector2Int, AnomalyCell> cells)
    {
        if (IsInside(position) == false)
            return;

        if (cells.ContainsKey(position))
            return;

        _frontier.Add(position);
    }
}