using System.Collections.Generic;
using UnityEngine;

namespace Base.Pool
{
    public class SimplePool : MonoBehaviour
    {
        [SerializeField] PoolObject _poolObjPrefab;
        List<PoolObject> _activeList = new List<PoolObject>();
        List<PoolObject> _deactiveList = new List<PoolObject>();

        public T Spawn<T>() where T : PoolObject
        {
            return Spawn<T>(transform);
        }
        public T Spawn<T>(Transform parent) where T : PoolObject
        {
            if (_deactiveList.Count > 0)
            {
                PoolObject obj = _deactiveList[0];
                _deactiveList.RemoveAt(0);
                if (obj == null)
                {
                    obj = Instantiate(_poolObjPrefab);
                }
                _activeList.Add(obj);
                obj.gameObject.SetActive(true);
                obj.transform.SetParent(parent);
                return obj as T;
            }
            else
            {
                PoolObject obj = Instantiate(_poolObjPrefab, parent);
                _activeList.Add(obj);
                return obj as T;
            }
        }
        public void Despawn(PoolObject obj)
        {
            if (_activeList.Contains(obj))
            {
                _activeList.Remove(obj);
            }
            _deactiveList.Add(obj);
            obj.transform.SetParent(transform);
        }
    }
}
