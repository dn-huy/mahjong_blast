using Base;
using UnityEngine;
using UnityEngine.UI;

namespace GamePlay
{
    public class PanelSettingGamePlay : UIPanelBase
    {
        [SerializeField] Button _btClose;

        private void Start()
        {
            _btClose.onClick.AddListener(OnClickClose);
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
    }
}
