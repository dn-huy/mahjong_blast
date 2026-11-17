using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Base
{
    [RequireComponent(typeof(Image))]
    public class UIColorTransition : UIAnimation
    {
        [SerializeField] Color _hideValue;
        [SerializeField] Color _showValue;
        Image _img;
        Image GetImage()
        {
            if (_img == null)
                _img = GetComponent<Image>();
            return _img;
        }
        public override void Show(bool immediately = false)
        {
            _tweener?.Kill();

            if (immediately)
            {
                GetImage().color = _showValue;
                RaiseOnShowComplete();
            }
            else
            {
                GetImage().color = _hideValue;
                _tweener = GetImage().DOColor(_showValue, duration);
                _tweener.SetEase(_ease);
                _tweener.OnComplete(RaiseOnShowComplete);
            }
        }

        public override void Hide(bool immediately = false)
        {
            _tweener?.Kill();

            if (immediately)
            {
                GetImage().color = _hideValue;
                RaiseOnHideComplete();
            }
            else
            {
                GetImage().color = _showValue;
                _tweener = GetImage().DOColor(_hideValue, duration);
                _tweener.SetEase(_ease);
                _tweener.OnComplete(RaiseOnHideComplete);
            }
        }
    }
}
