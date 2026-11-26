using Base.Pool2;
using UnityEngine;

namespace GamePlay
{
    public class GamePlayManager : Base.Singleton<GamePlayManager>
    {
        [SerializeField] ObjectPooling _pool;
        public ObjectPooling pool => _pool;
    }
}
