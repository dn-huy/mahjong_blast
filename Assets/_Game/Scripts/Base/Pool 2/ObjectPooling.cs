using System.Collections.Generic;
using UnityEngine;

namespace Base.Pool2
{
    public class ObjectPooling : MonoBehaviour
    {
        [SerializeField] int _maxPoolSize = 10;
        Dictionary<string, Pool> _poolDictionary = new();

        public PoolComponent Spawn(PoolComponent refPrefab)
        {
            string keyPool = refPrefab.keyPool;
            if (!_poolDictionary.ContainsKey(keyPool))
            {
                GameObject objNew = new GameObject(keyPool);
                objNew.transform.SetParent(transform);
                objNew.transform.localPosition = Vector3.zero;
                Pool newPool = objNew.AddComponent<Pool>();
                newPool.Init(refPrefab, maxPoolSize: _maxPoolSize);
                _poolDictionary.Add(keyPool, newPool);
            }
            PoolComponent obj = _poolDictionary[keyPool].SpawnObject();
            obj.SetParent(this);
            return obj;
        }
        public T Spawn<T>(PoolComponent refPrefab) where T : PoolComponent
        {
            return Spawn(refPrefab) as T;
        }
        public void ReleaseObjPool(PoolComponent obj)
        {
            string keyPool = obj.keyPool;
            if (_poolDictionary.ContainsKey(keyPool))
            {
                _poolDictionary[keyPool].Despawn(obj);
            }
        }
        public void ReleaseObjPool(params PoolComponent[] objList)
        {
            foreach (PoolComponent obj in objList)
            {
                if (_poolDictionary.ContainsKey(obj.keyPool))
                {
                    _poolDictionary[obj.keyPool].Despawn(obj);
                }
            }
        }
    }
}
