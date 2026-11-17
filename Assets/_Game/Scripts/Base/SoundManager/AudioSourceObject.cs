using Base.Pool2;
using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;

namespace Base.Sound
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioSourceObject : PoolComponent
    {
        ChanelPlayer _chanel;
        /// <summary>
        /// Dellay to check if can release in ms
        /// </summary>
        [SerializeField] int _delayToCheskSoundMs = 250;
        /// <summary>
        /// Unity audioSource
        /// </summary>
        AudioSource _audioSource;
        /// <summary>
        /// Conrete soundType
        /// </summary>
        Enum _sourceSoundType = null;
        /// <summary>
        /// Can this source play some sound?
        /// </summary>
        public bool isBusy { get; private set; } = false;
        /// <summary>
        /// 
        /// </summary>
        private CancellationTokenSource _cancellationTokenSource;

        bool _isPausing;
        bool _cantPause;

        private void Awake()
        {
            _audioSource = gameObject.GetComponent<AudioSource>();
            _cancellationTokenSource = new CancellationTokenSource();
        }

        private void OnDestroy()
        {
            _cancellationTokenSource.Cancel();
        }

        public void Setup(ChanelPlayer chanel, AudioMixerGroup mixerGroup)
        {
            _chanel = chanel;
            _audioSource.outputAudioMixerGroup = mixerGroup;
        }

        /// <summary>
        /// Play audio from soundInfo
        /// </summary>
        /// <param name="soundInfo"></param>
        /// <param name="loop">need loop this sound?</param>
        public void PlaySound<T>(T soundType, SoundInfo soundInfo, bool loop, int? audioIndex, float delay = 0, float pitch = 1) where T : Enum
        {
            if (soundInfo != null && soundInfo.clipInfoList != null && soundInfo.clipInfoList.Count > 0)
            {
                SoundInfo.ClipInfo clipInfo = soundInfo.GetAudioInfo(audioIndex);

                if (clipInfo.Clip == null)
                    return;

                _sourceSoundType = soundType;

                PlaySound(clipInfo.Clip, loop, clipInfo.Volume, delay, pitch, soundInfo.cantPause);
            }
        }
        /// <summary>
        /// Play audio from clip
        /// </summary>
        public void PlaySound(AudioClip clip, bool loop, float volume, float delay = 0, float pitch = 1, bool cantPause = false)
        {
            isBusy = true;
            _cantPause = cantPause;

            _audioSource.clip = clip;
            _audioSource.loop = loop;
            _audioSource.volume = volume;
            _audioSource.pitch = pitch;

            if (delay > 0)
                _audioSource.PlayDelayed(delay);
            else
                _audioSource.Play();

            if (!loop)
            {
                CheckForRelease();
            }
        }

        /// <summary>
        /// Release non loop audioSorce after sound stop playing
        /// </summary>
        private async void CheckForRelease()
        {
            while ((!_cancellationTokenSource.IsCancellationRequested && _audioSource.isPlaying && isBusy)
                || _isPausing)
            {
                await Task.Delay(_delayToCheskSoundMs);
            }
            if (!_cancellationTokenSource.IsCancellationRequested)
            {
                StopSound();
            }
        }

        public void StopSound()
        {
            _audioSource.Stop();
            _sourceSoundType = null;
            _audioSource.clip = null;
            _audioSource.loop = false;
            _cantPause = false;
            isBusy = false;
            _isPausing = false;
            _chanel.ReleaseAudioObject(this);
        }
        public void PauseSound()
        {
            if (isBusy && _cantPause == false)
            {
                _audioSource.Pause();
                _isPausing = true;
            }
        }
        public void ResumeSound()
        {
            if (isBusy)
            {
                _audioSource.UnPause();
                _isPausing = false;
            }
        }
        /// <summary>
        /// Check playing sound is match soundType
        /// </summary>
        public bool CheckSoundMatch<T>(T soundType) where T : Enum
        {
            return _sourceSoundType != null && _sourceSoundType.Equals(soundType);
        }
        public bool CheckSoundMatch(AudioClip clip)
        {
            return _audioSource.clip == clip;
        }
        public float GetAudioDuration()
        {
            if (_audioSource.clip == null)
                return 0;
            return _audioSource.clip.length;
        }
    }
}
