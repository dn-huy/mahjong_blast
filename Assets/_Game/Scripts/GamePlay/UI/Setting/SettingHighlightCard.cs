using UnityEngine;

namespace GamePlay
{
    public class SettingHighlightCard : ToggleSettingItem
    {
        protected override void Init()
        {
            _isOn = GlobalObject.instance.dataManager.settingData.highlightActiveCard;
        }

        protected override void OnValueChange()
        {
            GlobalObject.instance.dataManager.settingData.highlightActiveCard = _isOn;
            GamePlayEvent.HighlightActiveCard?.Invoke(_isOn);
        }
    }
}
