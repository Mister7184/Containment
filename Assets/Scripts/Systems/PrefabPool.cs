using System;
using UnityEngine;
using UnityEngine.Pool;

public class PrefabPool<T> where T : Component
{
    private readonly T _prefab;
    private readonly Transform _parent;

    private readonly ObjectPool<T> _pool;

    public PrefabPool(
        T prefab,
        Transform parent,
        int capacity,
        int maxSize)
    {
        if (prefab.gameObject.activeSelf)
        {
            throw new InvalidOperationException(
                $"Pool prefab {prefab.name} must be inactive.");
        }

        _prefab = prefab;
        _parent = parent;

        _pool = new ObjectPool<T>(
            Create,
            null,
            OnRelease,
            OnDestroy,
            true,
            capacity,
            maxSize);
    }

    public T GetInactive(Vector3 position)
    {
        T instance = _pool.Get();

        instance.transform.SetPositionAndRotation(
            position,
            Quaternion.identity);

        return instance;
    }

    public void Release(T instance)
    {
        _pool.Release(instance);
    }

    private T Create()
    {
        return UnityEngine.Object.Instantiate(
            _prefab,
            _parent);
    }

    private void OnRelease(T instance)
    {
        instance.gameObject.SetActive(false);
    }

    private void OnDestroy(T instance)
    {
        UnityEngine.Object.Destroy(instance.gameObject);
    }
}