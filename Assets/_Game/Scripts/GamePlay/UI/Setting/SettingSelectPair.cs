using UnityEngine;

namespace GamePlay
{
    public class SettingSelectPair : ToggleSettingItem
    {
        protected override void Init()
        {
            _isOn = GlobalObject.instance.dataManager.settingData.selectPair;
        }

        protected override void OnValueChange()
        {
            GlobalObject.instance.dataManager.settingData.selectPair = _isOn;
            GamePlayEvent.EnableSelectPair?.Invoke(_isOn);
        }
    }
}
