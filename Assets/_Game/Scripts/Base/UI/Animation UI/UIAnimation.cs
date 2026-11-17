using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;

namespace Base
{
    public abstract class UIAnimation : MonoBehaviour
    {
        [SerializeField] private float _duration = 0.25f;
        public float duration => _duration;
        [SerializeField] protected Ease _ease = Ease.Linear;
        protected Tweener _tweener;
        public event UnityAction onShowComplete;
        public event UnityAction onHideComplete;
        public abstract void Show(bool immediately = false);
        public abstract void Hide(bool immediately = false);
        public void SetDuration(float duration)
        {
            _duration = duration;
        }
        protected virtual void RaiseOnShowComplete()
        {
            onShowComplete?.Invoke();
        }
        protected virtual void RaiseOnHideComplete()
        {
            onHideComplete?.Invoke();
        }
    }
}
