using DG.Tweening;
using UnityEngine;

namespace GamePlay
{
    public class Stimulation : MonoBehaviour
    {
        [SerializeField] SpriteRenderer _sprRender;
        [SerializeField] float _scaleTime = 0.2f;
        [SerializeField] float _fadeTime = 0.5f;
        public void Show(Sprite img, Vector3 position)
        {
            gameObject.SetActive(true);
            CancelInvoke();
            _sprRender.sprite = img;
            transform.DOKill();
            _sprRender.DOKill();

            _sprRender.color = Color.white;
            transform.position = position;
            transform.rotation = Quaternion.Euler(0, 0, Random.Range(-10f, 10f));
            transform.localScale = Vector3.zero;
            transform.DOScale(1, _scaleTime);
            Invoke(nameof(Hide), 1);
        }
        public void Hide()
        {
            _sprRender.DOFade(0, _fadeTime).OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }
    }
}
