using DG.Tweening;
using UnityEngine;

namespace Base
{
    public class UIScale : UIAnimation
    {
        [SerializeField] Vector3 _hideValue = Vector3.zero;
        [SerializeField] Vector3 _showValue = Vector3.one;

        public override void Show(bool immediately = false)
        {
            _tweener?.Kill();

            if (immediately)
            {
                transform.localScale = _showValue;
                RaiseOnShowComplete();
            }
            else
            {
                transform.localScale = _hideValue;
                _tweener = transform.DOScale(_showValue, duration);
                _tweener.SetEase(_ease);
                _tweener.OnComplete(RaiseOnShowComplete);
            }
        }
        public override void Hide(bool immediately = false)
        {
            _tweener?.Kill();

            if (immediately)
            {
                transform.localScale = _hideValue;
                RaiseOnHideComplete();
            }
            else
            {
                transform.localScale = _showValue;
                _tweener = transform.DOScale(_hideValue, duration);
                _tweener.SetEase(_ease);
                _tweener.OnComplete(RaiseOnHideComplete);
            }
        }
    }
}
