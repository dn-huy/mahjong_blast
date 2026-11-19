using UnityEngine;

namespace GamePlay
{
    public class SettingDragCard : ToggleSettingItem
    {
        protected override void Init()
        {
            _isOn = GlobalObject.instance.dataManager.settingData.dragCard;
        }

        protected override void OnValueChange()
        {
            GlobalObject.instance.dataManager.settingData.dragCard = _isOn;
            GamePlayEvent.EnableDragCard?.Invoke(_isOn);
        }
    }
}
