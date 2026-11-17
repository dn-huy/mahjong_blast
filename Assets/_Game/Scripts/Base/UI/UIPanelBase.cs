using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace Base
{
    public abstract class UIPanelBase : MonoBehaviour
    {
        Canvas _canvas;
        Canvas canvas
        {
            get
            {
                if (_canvas == null)
                    InitCanvas();
                return _canvas;
            }
        }
        [SerializeField] RenderMode _renderMode;
        public RenderMode renderMode => _renderMode;
        public int sortingOrder => canvas.sortingOrder;
        [SerializeField] bool _useAnimator;
        [SerializeField] bool _allowCloseInOpeningState;
        protected PanelState _panelState = PanelState.Inactive;
        #region Animator
        [ShowIf(nameof(_useAnimator))]
        [SerializeField] Animator _animator;
        public Animator Animator => _animator;
        protected int _animShowHash;
        protected int _animHideHash;
        protected int _animLoopHash;
        #endregion

        #region UI Animation
        [HideIf(nameof(_useAnimator))]
        [SerializeField, BoxGroup("UI Animation")] UIAnimation[] _animations;
        [HideIf(nameof(_useAnimator))]
        [SerializeField, BoxGroup("UI Animation")] float _animDuration = 0.5f;
        #endregion

        protected UnityAction _onFullOpened;
        protected UnityAction _onClosed;
        protected virtual void Awake()
        {
            if (_useAnimator)
            {
                if (_animator != null)
                {
                    _animShowHash = Animator.StringToHash("Show");
                    _animHideHash = Animator.StringToHash("Hide");
                    _animLoopHash = Animator.StringToHash("Loop");
                }
            }
            else
            {
                if (_animations.Length > 0)
                {
                    _animations[0].onShowComplete += OnFullOpened;
                    _animations[0].onHideComplete += OnClosed;
                    foreach (UIAnimation anim in _animations)
                        anim.SetDuration(_animDuration);
                }
            }
            InitCanvas();
        }
        void InitCanvas()
        {
            if (_canvas == null)
            {
                _canvas = GetComponent<Canvas>();
                SetRenderMode(_renderMode);
            }
        }
        protected virtual void OnDisable()
        {
            _panelState = PanelState.Inactive;
        }
        #region Setting
        public void SetRenderMode(RenderMode renderMode)
        {
            _renderMode = renderMode;
            canvas.renderMode = renderMode;
        }
        public void SetCanvas(int sortOrder)
        {
            canvas.sortingOrder = sortOrder;
        }
        public void SetCanvas(Camera renderCamera, float planeDistance, string sortingLayer, int sortOrder)
        {
            Debug.Log("set canvas: " + renderCamera);
            canvas.worldCamera = renderCamera;
            canvas.planeDistance = planeDistance;
            canvas.sortingLayerName = sortingLayer;
            canvas.sortingOrder = sortOrder;
        }
        public void SetCanvas(Camera renderCamera)
        {
            canvas.worldCamera = renderCamera;
        }
        #endregion
        #region Show method
        public virtual void Show(UnityAction callback = null)
        {
            gameObject.SetActive(true);
            _onFullOpened = callback;
            if (_useAnimator)
            {
                if (_animator != null)
                {
                    _panelState = PanelState.Opening;
                    _animator.Play(_animShowHash, 0, 0);
                    return;
                }
            }
            else
            {
                if (_animations.Length > 0)
                {
                    _panelState = PanelState.Opening;
                    for (int i = 0; i < _animations.Length; i++)
                        _animations[i].Show();
                    return;
                }
            }
            OnFullOpened();
        }
        public void ShowImmediately()
        {
            gameObject.SetActive(true);
            if (_useAnimator)
            {
                if (_animator != null)
                    _animator.Play(_animShowHash, 0, 1);
            }
            else
                for (int i = 0; i <= _animations.Length; i++)
                    _animations[i].Show(true);
        }

        protected virtual void OnFullOpened()
        {
            _panelState = PanelState.FullOpened;
            _onFullOpened?.Invoke();
            _onFullOpened = null;
        }
        #endregion

        #region Hide method
        public virtual void Hide(UnityAction callback = null)
        {
            if (_panelState == PanelState.Closing ||
                _panelState == PanelState.Inactive ||
                (_allowCloseInOpeningState == false && _panelState == PanelState.Opening))
                return;
            _panelState = PanelState.Closing;
            _onClosed = callback;
            if (_useAnimator)
            {
                if (_animator != null)
                {
                    _animator.SetTrigger("Hide");
                    return;
                }
            }
            else
            {
                if (_animations.Length > 0)
                {
                    for (int i = 0; i < _animations.Length; i++)
                        _animations[i].Hide();
                    return;
                }
            }
            OnClosed();
        }

        protected virtual void OnClosed()
        {
            gameObject.SetActive(false);
            _onClosed?.Invoke();
            _onClosed = null;
        }
        #endregion

        #region Animation Event
        /// <summary>
        /// Event added at end of show animation.
        /// </summary>
        public void OnEndAnimationShowEvent()
        {
            OnFullOpened();
        }
        /// <summary>
        /// Event added at end of hide animation.
        /// </summary>
        public void OnEndAnimationHideEvent()
        {
            OnClosed();
        }
        #endregion

        #region Button On Click
        public virtual void OnClickOpen()
        {
            Helper.UIHelper.SingleInteractUI(() =>
            {
                Show();
            });
        }
        public virtual void OnClickClose()
        {
            Helper.UIHelper.SingleInteractUI(() =>
            {
                Hide();
            });
        }
        #endregion
        #region Editor
#if UNITY_EDITOR
        [Button]
        void DetectUIAnimations()
        {
            _animations = GetComponentsInChildren<UIAnimation>();
        }
#endif
        #endregion
        protected enum PanelState
        {
            Inactive,
            Opening,
            Closing,
            FullOpened,
        }
    }
}
