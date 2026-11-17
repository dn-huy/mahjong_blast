using DG.Tweening;
using DG.Tweening.Core.Easing;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Base
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] Image progressBar;
        [SerializeField] float initLoadTime = 6f;
#if UNITY_EDITOR
        [Tooltip("First loading duration in editor")]
        [SerializeField] float editorInitLoadTime = 1f;
#endif
        [SerializeField] AnimationCurve loadingCurve;
        const float SHOW_AOA_PROGRESS = 0.85f;
        bool showAOA;
        bool isFirstLoad = true;
        UnityAction onLoadComplete;
        const float DEFAULT_LOAD_TIME = 2f;
//        private void Start()
//        {
//#if UNITY_EDITOR
//            initLoadTime = editorInitLoadTime;
//#endif
//            onLoadComplete = () =>
//            {
//            };
//            SetupLoading(initLoadTime);
//        }
        private void Update()
        {
            if (showAOA && progressBar.fillAmount >= SHOW_AOA_PROGRESS)
            {
                showAOA = false;
                //show ad here
            }
        }
        public void ShowFirstLoad(UnityAction callback)
        {
            if (isFirstLoad == false)
                return;
            isFirstLoad = true;
#if UNITY_EDITOR
            initLoadTime = editorInitLoadTime;
#endif
            onLoadComplete = callback;
            SetupLoading(initLoadTime);
        }
        public void ShowLoading(float duration, bool showAOA)
        {
            if (isFirstLoad)
                return;
            this.showAOA = showAOA;
            SetupLoading(duration);
        }
        public void ShowLoading(float duration, bool showAOA, UnityAction callback)
        {
            if (isFirstLoad)
                return;
            onLoadComplete = callback;
            ShowLoading(duration, showAOA);
        }
        void SetupLoading(float duration)
        {
            progressBar.DOKill();
            progressBar.fillAmount = 0;
            progressBar.DOFillAmount(1, duration).SetEase(loadingCurve).OnComplete(() =>
            {
                LoadingComplete();
            });
            gameObject.SetActive(true);
        }
        void LoadingComplete()
        {
            onLoadComplete?.Invoke();
            onLoadComplete = null;
            if (isFirstLoad)
                isFirstLoad = false;
            gameObject.SetActive(false);
        }
    }
}
