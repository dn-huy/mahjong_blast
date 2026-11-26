using Base.Pool2;
using UnityEngine;

namespace GamePlay
{
    public class BlockEffect : PoolComponent
    {
        [SerializeField] Animator _anim;
        const string AnimShow = "Show";
        public void Show(Vector3 position)
        {
            transform.position = position;
            _anim.Play(AnimShow, 0, 0);
        }
    }
}
