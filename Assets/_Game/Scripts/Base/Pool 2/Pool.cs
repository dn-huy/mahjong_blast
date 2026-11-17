using UnityEngine;
using UnityEngine.Pool;

namespace Base.Pool2
{
    public class Pool : MonoBehaviour
    {
        PoolType _poolType;
        private bool _collectionChecks
        {
            get
            {
#if UNITY_EDITOR
                return true;
#endif
                return false;
            }
        }
        private int _maxPoolSize = 10;
        const int _defaultCapacity = 10;
        private PoolComponent _prefab;
        private IObjectPool<PoolComponent> _pool;
        private IObjectPool<PoolComponent> IPool
        {
            get
            {
                if (_pool == null)
                {
                    if (_poolType == PoolType.Stack)
                        _pool = new ObjectPool<PoolComponent>(CreatePooledItem, OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, _collectionChecks, _defaultCapacity, _maxPoolSize);
                    else
                        _pool = new LinkedPool<PoolComponent>(CreatePooledItem, OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, _collectionChecks, _maxPoolSize);
                }
                return _pool;
            }
        }

        public void Init(PoolComponent prefab, PoolType poolType = PoolType.Stack, int maxPoolSize = 10)
        {
            _prefab = prefab;
            _poolType = poolType;
            _maxPoolSize = maxPoolSize;
        }
        public PoolComponent SpawnObject()
        {
            return IPool.Get();
        }

        public void Despawn(PoolComponent obj)
        {
            IPool.Release(obj);
            obj.transform.SetParent(transform);
        }

        PoolComponent CreatePooledItem()
        {
            return Instantiate(_prefab, transform);
        }

        void OnReturnedToPool(PoolComponent obj)
        {
            obj.gameObject.SetActive(false);
        }

        void OnTakeFromPool(PoolComponent obj)
        {
            obj.gameObject.SetActive(true);
        }

        void OnDestroyPoolObject(PoolComponent obj)
        {
            Destroy(obj.gameObject);
        }
    }
    public enum PoolType
    {
        Stack,
        Linked
    }
}