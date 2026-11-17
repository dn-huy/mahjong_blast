using UnityEngine;

namespace Base
{
    public class BlockUIRaycast : MonoBehaviour
    {
        [SerializeField] GameObject _blockRaycastImg;
        public void SetBlockUIRaycast(bool isBlock)
        {
            _blockRaycastImg.SetActive(isBlock);
        }
    }
}
