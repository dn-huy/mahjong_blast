using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Base
{
    [RequireComponent(typeof(RectTransform))]
    public class UIMove : UIAnimation
    {
        [SerializeField] Vector3 _hidePos;
        [SerializeField] Vector3 _showPos;

        RectTransform _rectTran;
        RectTransform GetRectTran()
        {
            if (_rectTran == null)
                _rectTran = GetComponent<RectTransform>();
            return _rectTran;
        }

        public override void Show(bool immediately = false)
        {
            _tweener?.Kill();

            if (immediately)
            {
                GetRectTran().anchoredPosition3D = _showPos;
                RaiseOnShowComplete();
            }
            else
            {
                GetRectTran().anchoredPosition3D = _hidePos;
                _tweener = GetRectTran().DOAnchorPos3D(_showPos, duration);
                _tweener.SetEase(_ease);
                _tweener.OnComplete(RaiseOnShowComplete);
            }
        }
        public override void Hide(bool immediately = false)
        {
            _tweener?.Kill();

            if (immediately)
            {
                GetRectTran().anchoredPosition3D = _hidePos;
                RaiseOnHideComplete();
            }
            else
            {
                GetRectTran().anchoredPosition3D = _showPos;
                _tweener = GetRectTran().DOAnchorPos3D(_hidePos, duration);
                _tweener.SetEase(_ease);
                _tweener.OnComplete(RaiseOnHideComplete);
            }
        }
    }
}
