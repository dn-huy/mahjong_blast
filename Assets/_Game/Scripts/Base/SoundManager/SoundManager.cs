using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Base.Sound
{
    public class SoundManager : Singleton<SoundManager>
    {
        [SerializeField] AudioChanelDictionary _audioChanelDic;

        [SerializeField] AudioMixer _audioMixer;
        protected override void OnAwake()
        {
            foreach (ChanelPlayer chanel in _audioChanelDic.Values)
                chanel.Init(_audioMixer);
        }
        private void Start()
        {
            if (GlobalObject.instance.dataManager.settingData.sound == false)
                SetChanel(AudioChanel.SFX, false);
            if (GlobalObject.instance.dataManager.settingData.music == false)
                SetChanel(AudioChanel.Music, false);
        }

        public void SetChanel(AudioChanel chanel, bool isOn)
        {
            _audioChanelDic[chanel].SetOnOff(isOn);
        }
        public void SetMasterSound(bool isOn)
        {
            _audioMixer.SetFloat("Master", isOn ? 0 : -80);
        }

        ChanelPlayer GetChanelPlayer<T>(T soundType) where T : Enum
        {
            switch (soundType)
            {
                default:
                case SFXEnum:
                    return _audioChanelDic[AudioChanel.SFX];
                case MusicEnum:
                    return _audioChanelDic[AudioChanel.Music];
            }
        }

        #region Play audio method
        /// <summary>
        /// Play sound once time,
        /// if audioIndex = null => Play random clip
        /// </summary>
        public AudioSourceObject PlayAudioOnce<T>(T soundType, int? audioIndex = null, float delay = 0, float pitch = 1) where T : Enum
        {
            return GetChanelPlayer(soundType).PlayAudioOnce(soundType, audioIndex, delay, pitch);
        }
        /// <summary>
        /// Play sound once time
        /// </summary>
        public AudioSourceObject PlayAudioOnce(AudioClip clip, AudioChanel chanel, float volume = 1, float delay = 0, float pitch = 1, bool cantPause = false)
        {
            return _audioChanelDic[chanel].PlayAudioOnce(clip, volume, delay, pitch, cantPause);
        }

        /// <summary>
        /// Play sound while factor = true,
        /// if audioIndex = null => Play random clip.
        /// Example: PlayAudioLoop?.Invoke(SoundType.MainMelody, () => true);
        /// </summary>
        public AudioSourceObject PlayAudioLoop<T>(T soundType, Func<bool> factor, int? audioIndex = null, float pitch = 1) where T : Enum
        {
            return GetChanelPlayer(soundType).PlayAudioLoop(soundType, factor, audioIndex, pitch);
        }
        /// <summary>
        /// Play sound while factor = true,
        /// Example: PlayAudioLoop?.Invoke(AudioClip, () => true);
        /// </summary>
        public AudioSourceObject PlayAudioLoop(AudioClip clip, AudioChanel chanel, Func<bool> factor, float volume = 1, float delay = 0, float pitch = 1, bool cantPause = false)
        {
            return _audioChanelDic[chanel].PlayAudioLoop(clip, factor, volume, pitch, cantPause);
        }


        #endregion

        #region Stop audio method
        /// <summary>
        /// Stop all sounds with some sound type - immediately
        /// </summary>
        /// <param name="soundType"></param>
        public void StopAudio<T>(T soundType) where T : Enum
        {
            GetChanelPlayer(soundType).StopAudio(soundType);
        }

        public void StopAudio(AudioClip clip, AudioChanel chanel)
        {
            _audioChanelDic[chanel].StopAudio(clip);
        }

        /// <summary>
        /// Stop all sound from chanel
        /// </summary>
        public void StopAllAudio(AudioChanel chanel)
        {
            _audioChanelDic[chanel].StopAllAudio();
        }

        /// <summary>
        /// Stop all sound immediately
        /// </summary>
        public void StopAllAudio()
        {
            foreach (ChanelPlayer chanel in _audioChanelDic.Values)
                chanel.StopAllAudio();
        }
        #endregion

        #region Pause - resume audio method
        public void PauseAudio<T>(T soundType) where T : Enum
        {
            GetChanelPlayer(soundType).PauseAudio(soundType);
        }
        public void PauseAudio(AudioClip clip, AudioChanel chanel)
        {
            _audioChanelDic[chanel].PauseAudio(clip);
        }
        public void PauseAllAudio(AudioChanel chanel)
        {
            _audioChanelDic[chanel].PauseAllAudio();
        }
        public void PauseAllAudio()
        {
            foreach (ChanelPlayer chanel in _audioChanelDic.Values)
                chanel.PauseAllAudio();
        }

        public void ResumeAudio<T>(T soundType) where T : Enum
        {
            GetChanelPlayer(soundType).ResumeAudio(soundType);
        }
        public void ResumeAudio(AudioClip clip, AudioChanel chanel)
        {
            _audioChanelDic[chanel].ResumeAudio(clip);
        }
        public void ResumeAllAudio(AudioChanel chanel)
        {
            _audioChanelDic[chanel].ResumeAllAudio();
        }
        public void ResumeAllAudio()
        {
            foreach (ChanelPlayer chanel in _audioChanelDic.Values)
                chanel.ResumeAllAudio();
        }
        #endregion

        [Serializable]
        class AudioChanelDictionary : UnitySerializedDictionary<AudioChanel, ChanelPlayer> { }
    }
}
