using UnityEngine;

namespace Base.Pool2
{
    public class PoolComponent : MonoBehaviour
    {
        ObjectPooling _parentPool;
        public void SetParent(ObjectPooling pool)
        {
            _parentPool = pool;
        }
        public string keyPool;
        public void ReturnToPool()
        {
            _parentPool.ReleaseObjPool(this);
        }
    }
}