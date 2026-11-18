using Base.Helper;
using Base.Sound;
using UnityEngine;
using UnityEngine.UI;

namespace GamePlay
{
    public class PanelLose : Base.UIPanelBase
    {
        [SerializeField] Button _btRetry;
        private void Start()
        {
            _btRetry.onClick.AddListener(OnClickRetry);
        }
        private void OnEnable()
        {
            GameEvent.PopupOpen?.Invoke(this);
            SoundManager.instance.PlayAudioOnce(SFXEnum.Lose);
        }
        protected override void OnDisable()
        {
            base.OnDisable();
            GameEvent.PopupClose?.Invoke(this);
        }
        void OnClickRetry()
        {
            UIHelper.SingleInteractUI(() =>
            {
                BoardManager.instance.GenerateLevel();
                Hide();
            });
        }
    }
}
