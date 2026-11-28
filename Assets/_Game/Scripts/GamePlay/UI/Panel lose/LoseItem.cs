using UnityEngine;
using UnityEngine.UI;

namespace GamePlay
{
    public class LoseItem : MonoBehaviour
    {
        [SerializeField] Animator _anim;
        [SerializeField] Image _cardFace;
        const string ANIM_SHOW = "Show";
        public void Show(Sprite cardFace)
        {
            gameObject.SetActive(true);
            _anim.Play(ANIM_SHOW, 0, 0);
            _cardFace.sprite = cardFace;
            _cardFace.SetNativeSize();
        }
    }
}
