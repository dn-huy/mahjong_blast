using System.Collections.Generic;
using UnityEngine;

namespace Base.Pool
{
    public class PoolController : MonoBehaviour
    {
        public class Pool
        {
            public List<PoolObject> activeList = new List<PoolObject>();
            public List<PoolObject> deactiveList = new List<PoolObject>();
            public uint maxPoolObj;
            public void CleanPool()
            {
                CleanActivePool();
                CleanDeactivePool();
            }
            public void CleanActivePool()
            {
                for (int i = 0; i < activeList.Count; i++)
                    Destroy(activeList[i].gameObject);
                activeList.Clear();
            }
            public void CleanDeactivePool()
            {
                for (int i = 0; i < deactiveList.Count; i++)
                    Destroy(deactiveList[i].gameObject);
                deactiveList.Clear();
            }
        }
        Dictionary<string, Pool> _poolingDict;

        private void Awake()
        {
            _poolingDict ??= new Dictionary<string, Pool>();
        }
        public void RemoveAllPool()
        {
            foreach (var pool in _poolingDict)
            {
                pool.Value.CleanPool();
            }
            _poolingDict.Clear();
        }
        public void RemovePool(string key)
        {
            if (_poolingDict.ContainsKey(key))
            {
                _poolingDict[key].CleanPool();
                _poolingDict.Remove(key);
            }
        }
        public PoolObject Spawn(PoolObject refPrefabs)
        {
            return Spawn(refPrefabs, transform);
        }
        public PoolObject Spawn(PoolObject refPrefabs, Transform parent)
        {
            string key = refPrefabs.objectKey;
            if (_poolingDict.ContainsKey(key))
            {
                if (_poolingDict[key].deactiveList.Count > 0)
                {
                    PoolObject obj = _poolingDict[key].deactiveList[0];
                    _poolingDict[key].deactiveList.RemoveAt(0);
                    if (obj == null)
                    {
                        obj = Instantiate(refPrefabs);
                    }
                    _poolingDict[key].activeList.Add(obj);
                    obj.gameObject.SetActive(true);
                    obj.transform.SetParent(parent);
                    return obj;
                }
                else
                {
                    PoolObject obj = Instantiate(refPrefabs, parent);
                    _poolingDict[key].activeList.Add(obj);
                    return obj;
                }
            }
            else
            {
                Pool newPool = new Pool();
                newPool.maxPoolObj = refPrefabs.MaxPoolObj;
                PoolObject obj = Instantiate(refPrefabs, parent);
                newPool.activeList.Add(obj);
                _poolingDict.Add(key, newPool);
                return obj;
            }
        }

        public void Despawn(PoolObject obj)
        {
            string key = obj.objectKey;
            if (_poolingDict.ContainsKey(key))
            {
                if (_poolingDict[key].activeList.Contains(obj))
                    _poolingDict[key].activeList.Remove(obj);

                if (_poolingDict[key].deactiveList.Count < _poolingDict[key].maxPoolObj)
                    _poolingDict[key].deactiveList.Add(obj);
                else
                {
                    Destroy(obj.gameObject);
                    return;
                }
            }
            else
            {
                Pool newPool = new Pool();
                newPool.maxPoolObj = obj.MaxPoolObj;
                newPool.deactiveList.Add(obj);
                _poolingDict.Add(key, newPool);
            }
            obj.gameObject.SetActive(false);
            obj.transform.SetParent(transform);
        }

        public void SetMaxPoolObj(PoolObject refPrefabs, uint maxPoolObj)
        {
            string key = refPrefabs.objectKey;

            if (_poolingDict.ContainsKey(refPrefabs.objectKey))
            {
                _poolingDict[key].maxPoolObj = maxPoolObj;
            }
            else
            {
                Pool newPool = new Pool();
                newPool.maxPoolObj = maxPoolObj;
                _poolingDict.Add(key, newPool);
            }
        }
    }
}
