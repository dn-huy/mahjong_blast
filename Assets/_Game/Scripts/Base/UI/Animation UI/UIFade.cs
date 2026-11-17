using DG.Tweening;
using UnityEngine;

namespace Base
{
    [RequireComponent(typeof(CanvasGroup))]
    public class UIFade : UIAnimation
    {
        [SerializeField] float _hideValue = 0;
        [SerializeField] float _showValue = 1;
        CanvasGroup _canvasGr;
        CanvasGroup GetCanvasGr()
        {
            if (_canvasGr == null)
                _canvasGr = GetComponent<CanvasGroup>();
            return _canvasGr;
        }

        public override void Show(bool immediately = false)
        {
            _tweener?.Kill();

            if (immediately)
            {
                GetCanvasGr().alpha = _showValue;
                RaiseOnShowComplete();
            }
            else
            {
                GetCanvasGr().alpha = _hideValue;
                _tweener = _canvasGr.DOFade(_showValue, duration);
                _tweener.SetEase(_ease);
                _tweener.OnComplete(RaiseOnShowComplete);
            }
        }
        public override void Hide(bool immediately = false)
        {
            _tweener?.Kill();

            if (immediately)
            {
                GetCanvasGr().alpha = _hideValue;
                RaiseOnHideComplete();
            }
            else
            {
                GetCanvasGr().alpha = _showValue;
                _tweener = _canvasGr.DOFade(_hideValue, duration);
                _tweener.SetEase(_ease);
                _tweener.OnComplete(RaiseOnHideComplete);
            }
        }
    }
}
