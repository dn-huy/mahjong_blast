using UnityEngine;

namespace Base.Pool
{
    public class PoolObject : MonoBehaviour
    {
        public string objectKey;
        [SerializeField] uint _maxPoolObj = 10;
        public uint MaxPoolObj => _maxPoolObj;
    }
}
