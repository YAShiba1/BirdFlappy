using UnityEngine;
using UnityEngine.Pool;

public abstract class Spawner<T> : MonoBehaviour where T : PoolableObject
{
    [SerializeField] private T _prefab;
    [SerializeField] private int _poolCapacity = 20;

    private ObjectPool<T> _pool;

    private void Awake()
    {
                _pool = new ObjectPool<T>(
            createFunc: CreateItem,
            actionOnGet: (item) => item.gameObject.SetActive(true),
            actionOnRelease: (item) => item.gameObject.SetActive(false),
            actionOnDestroy: (item) => Destroy(item.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolCapacity
        );
    }

    public virtual T Spawn(Vector3 position, Quaternion rotation)
    {
        T item = _pool.Get();

        item.ResetState();

        item.transform.SetPositionAndRotation(position, rotation);

        return item;
    }

    private T CreateItem()
    {
        T item = Instantiate(_prefab);

        item.Initialize(ReturnItemToPool);

        return item;
    }

    private void ReturnItemToPool(PoolableObject item)
    {
        _pool.Release((T) item);
    }
}
