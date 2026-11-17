using UnityEngine;

namespace Base
{
    public abstract class ToggleSoundHapticBase : MonoBehaviour
    {
        [SerializeField] private TypeToogle _type = default;

        protected bool _isOn;

        private void Start()
        {
            switch (_type)
            {
                case TypeToogle.ToogleHapic:
                    _isOn = GlobalObject.instance.dataManager.settingData.haptic;
                    break;
                case TypeToogle.ToogleSound:
                    _isOn = GlobalObject.instance.dataManager.settingData.sound;
                    break;
                case TypeToogle.TooggleMusic:
                    _isOn = GlobalObject.instance.dataManager.settingData.music;
                    break;
                case TypeToogle.ToogleMasterSound:
                    _isOn = GlobalObject.instance.dataManager.settingData.masterSound;
                    break;
            }

            UpdateUI(false);
        }

        protected abstract void UpdateUI(bool isAnimate = true);

        public void ClickMe()
        {
            _isOn = !_isOn;
            UpdateUI();

            switch (_type)
            {
                case TypeToogle.ToogleHapic:
                    GlobalObject.instance.dataManager.settingData.haptic = _isOn;
                    HapticManager.SetHaptic(_isOn);
                    break;
                case TypeToogle.ToogleSound:
                    GlobalObject.instance.dataManager.settingData.sound = _isOn;
                    Sound.SoundManager.instance.SetChanel(Sound.AudioChanel.SFX, _isOn);
                    break;
                case TypeToogle.TooggleMusic:
                    GlobalObject.instance.dataManager.settingData.music = _isOn;
                    Sound.SoundManager.instance.SetChanel(Sound.AudioChanel.Music, _isOn);
                    break;
                case TypeToogle.ToogleMasterSound:
                    GlobalObject.instance.dataManager.settingData.masterSound = _isOn;
                    break;
            }
            HapticManager.PlayHaptic();
            Sound.SoundManager.instance.PlayAudioOnce(Sound.SFXEnum.ButtonOnclick);
        }
    }

    public enum TypeToogle
    {
        TooggleMusic,
        ToogleSound,
        ToogleHapic,
        ToogleMasterSound
    }
}