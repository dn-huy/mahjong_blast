using Base.Helper;
using UnityEngine;
using UnityEngine.UI;

namespace GamePlay
{
    public class PanelWin : Base.UIPanelBase
    {
        [SerializeField] Button _btNext;
        private void Start()
        {
            _btNext.onClick.AddListener(OnClickNext);
        }
        private void OnEnable()
        {
            GameEvent.PopupOpen?.Invoke(this);
        }
        protected override void OnDisable()
        {
            base.OnDisable();
            GameEvent.PopupClose?.Invoke(this);
        }
        void OnClickNext()
        {
            UIHelper.SingleInteractUI(() =>
            {
                BoardManager.instance.GenerateLevel();
                Hide();
            });
        }
    }
}
