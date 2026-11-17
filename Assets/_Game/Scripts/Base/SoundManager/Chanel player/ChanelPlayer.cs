using Base.Pool2;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;

namespace Base.Sound
{
    public abstract class ChanelPlayer : MonoBehaviour
    {
        [SerializeField] SoundStorageSO _soundStorageSO;
        [SerializeField] AudioSourceObject _audioSourcePrefab;
        [SerializeField] ObjectPooling _audioSourcePool;
        /// <summary>
        /// Dellay to check continuous factor in ms
        /// </summary>
        [SerializeField] int _delayToCheckSoundMs = 250;
        [SerializeField] string _audioMixerGroupName;
        string _volumeExposedParameter => _audioMixerGroupName;

        protected float _startVolume;
        protected AudioMixerGroup _mixerGroup;
        readonly List<AudioSourceObject> _activeAudioSourceList = new List<AudioSourceObject>();
        CancellationTokenSource _cancellationTokenSource;

        protected virtual void Awake()
        {
            _cancellationTokenSource = new CancellationTokenSource();
        }
        private void OnDestroy()
        {
            _cancellationTokenSource.Cancel();
        }

        /// <summary>
        /// Starting create pool of audioSources
        /// </summary>
        public void Init(AudioMixer audioMixer)
        {
            _mixerGroup = GetMixerGroup(audioMixer);
            _mixerGroup.audioMixer.GetFloat(_volumeExposedParameter, out _startVolume);
        }

        AudioMixerGroup GetMixerGroup(AudioMixer audioMixer)
        {
            AudioMixerGroup[] groups = audioMixer.FindMatchingGroups(_audioMixerGroupName);
            if (groups.Length > 0)
                return groups[0];
            return null;
        }

        /// <summary>
        /// Check audioSource is looping with concrete soundType
        /// </summary>
        private bool CheckAudioLoop<T>(T soundType) where T : Enum
        {
            AudioSourceObject audioObj = _activeAudioSourceList.Find(someSource => someSource.CheckSoundMatch(soundType));
            if (audioObj == null)
                return false;
            else
                return audioObj.isBusy;
        }

        /// <summary>
        /// Check audioSource is looping with concrete audio clip
        /// </summary>
        private bool CheckAudioLoop(AudioClip clip)
        {
            AudioSourceObject audioObj = _activeAudioSourceList.Find(someSource => someSource.CheckSoundMatch(clip));
            if (audioObj == null)
                return false;
            else
                return audioObj.isBusy;
        }

        /// <summary>
        /// Find first free audioSource in pool. If no free audioSource - add new and find it
        /// </summary>
        /// <returns></returns>
        private AudioSourceObject GetFreeAudioSource()
        {
            AudioSourceObject audioObj = _audioSourcePool.Spawn<AudioSourceObject>(_audioSourcePrefab);
            audioObj.Setup(this, _mixerGroup);
            _activeAudioSourceList.Add(audioObj);
            return audioObj;
        }

        public void SetOnOff(bool isOn)
        {
            _mixerGroup.audioMixer.SetFloat(_volumeExposedParameter, isOn ? _startVolume : -80);
        }

        public void ReleaseAudioObject(AudioSourceObject audioObject)
        {
            _activeAudioSourceList.Remove(audioObject);
            _audioSourcePool.ReleaseObjPool(audioObject);
        }

        #region Play audio method
        public AudioSourceObject PlayAudioOnce<T>(T soundType, int? audioIndex, float delay, float pitch) where T : Enum
        {
            try
            {
                SoundInfo sound = _soundStorageSO.GetSoundInfo(soundType);
                AudioSourceObject audioObj = GetFreeAudioSource();
                audioObj.PlaySound(soundType, sound, false, audioIndex, delay, pitch);
                return audioObj;
            }
            catch (Exception ex)
            {
#if UNITY_EDITOR
                Debug.LogError($"Problem with SoundManager:\n{ex}");
#endif
                return null;
            }
        }
        public AudioSourceObject PlayAudioOnce(AudioClip clip, float volume, float delay, float pitch, bool cantPause)
        {
            try
            {
                AudioSourceObject audioObj = GetFreeAudioSource();
                audioObj.PlaySound(clip, false, volume, delay, pitch, cantPause);
                return audioObj;
            }
            catch (Exception ex)
            {
#if UNITY_EDITOR
                Debug.LogError($"Problem with SoundManager:\n{ex}");
#endif
                return null;
            }
        }

        /// <summary>
        /// Play sound while factor = true.
        /// Example: PlayAudioLoop?.Invoke(SoundType.MainMelody, () => true);
        /// </summary>
        public AudioSourceObject PlayAudioLoop<T>(T soundType, Func<bool> factor, int? audioIndex, float pitch) where T : Enum
        {
            try
            {
                if (CheckAudioLoop(soundType))
                    return null;

                SoundInfo sound = _soundStorageSO.GetSoundInfo(soundType);
                AudioSourceObject audioObj = GetFreeAudioSource();
                audioObj.PlaySound(soundType, _soundStorageSO.GetSoundInfo(soundType), true, audioIndex, pitch: pitch);
                CheckReleaseAudioLoop(audioObj, factor);

                return audioObj;
            }
            catch (Exception ex)
            {
#if UNITY_EDITOR
                Debug.LogError($"Problem with SoundManager:\n{ex}");
#endif
            }
            return null;
        }

        /// <summary>
        /// Play sound while factor = true.
        /// Example: PlayAudioLoop?.Invoke(AudioClip, () => true);
        /// </summary>
        public AudioSourceObject PlayAudioLoop(AudioClip clip, Func<bool> factor, float volume, float pitch, bool cantPause)
        {
            try
            {
                if (CheckAudioLoop(clip))
                    return null;

                AudioSourceObject audioObj = GetFreeAudioSource();
                audioObj.PlaySound(clip, true, volume, pitch: pitch, cantPause: cantPause);
                CheckReleaseAudioLoop(audioObj, factor);

                return audioObj;
            }
            catch (Exception ex)
            {
#if UNITY_EDITOR
                Debug.LogError($"Problem with SoundManager:\n{ex}");
#endif
            }
            return null;
        }

        async void CheckReleaseAudioLoop(AudioSourceObject audioObj, Func<bool> factor)
        {
            while (!_cancellationTokenSource.IsCancellationRequested
                && factor.Invoke()
                && audioObj != null && audioObj.isBusy)
            {
                await Task.Delay(_delayToCheckSoundMs);
            }

            if (!_cancellationTokenSource.IsCancellationRequested)
            {
                audioObj.StopSound();
            }
        }
        #endregion

        #region Stop audio method
        public void StopAudio<T>(T soundType) where T : Enum
        {
            List<AudioSourceObject> audioList = _activeAudioSourceList.FindAll(someSource => someSource.CheckSoundMatch(soundType));
            if (audioList != null && audioList.Count > 0)
            {
                for (int i = 0; i < audioList.Count; i++)
                {
                    audioList[i].StopSound();
                }
            }
        }
        public void StopAudio(AudioClip clip)
        {
            List<AudioSourceObject> audioList = _activeAudioSourceList.FindAll(someSource => someSource.CheckSoundMatch(clip));
            if (audioList != null && audioList.Count > 0)
            {
                for (int i = 0; i < audioList.Count; i++)
                {
                    audioList[i].StopSound();
                }
            }
        }
        public void StopAllAudio()
        {
            foreach (AudioSourceObject audioObj in _activeAudioSourceList)
                audioObj.StopSound();
        }
        #endregion

        #region Pause - resume audio method
        public void PauseAudio<T>(T soundType) where T : Enum
        {
            List<AudioSourceObject> audioList = _activeAudioSourceList.FindAll(someSource => someSource.CheckSoundMatch(soundType)); ;
            if (audioList != null && audioList.Count > 0)
            {
                foreach (AudioSourceObject item in audioList)
                    item.PauseSound();
            }
        }
        public void PauseAudio(AudioClip clip)
        {
            List<AudioSourceObject> audioList = _activeAudioSourceList.FindAll(someSource => someSource.CheckSoundMatch(clip)); ;
            if (audioList != null && audioList.Count > 0)
            {
                foreach (AudioSourceObject item in audioList)
                    item.PauseSound();
            }
        }
        public void PauseAllAudio()
        {
            foreach (AudioSourceObject audioObj in _activeAudioSourceList)
                audioObj.PauseSound();
        }
        public void ResumeAudio<T>(T soundType) where T : Enum
        {
            List<AudioSourceObject> audioList = _activeAudioSourceList.FindAll(someSource => someSource.CheckSoundMatch(soundType)); ;
            if (audioList != null && audioList.Count > 0)
            {
                foreach (AudioSourceObject item in audioList)
                    item.ResumeSound();
            }
        }
        public void ResumeAudio(AudioClip clip)
        {
            List<AudioSourceObject> audioList = _activeAudioSourceList.FindAll(someSource => someSource.CheckSoundMatch(clip)); ;
            if (audioList != null && audioList.Count > 0)
            {
                foreach (AudioSourceObject item in audioList)
                    item.ResumeSound();
            }
        }
        public void ResumeAllAudio()
        {
            foreach (AudioSourceObject audioObj in _activeAudioSourceList)
                audioObj.ResumeSound();
        }
        #endregion
    }
}
