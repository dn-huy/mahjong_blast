using System;
using System.Collections.Generic;
using UnityEngine;

namespace Base.Sound
{
    [Serializable]
    public class SoundInfo
    {
        [SerializeField] List<ClipInfo> _clipInfoList;
        public List<ClipInfo> clipInfoList => _clipInfoList;
        public bool cantPause;
        public ClipInfo GetAudioInfo(int? index = null)
        {
            if (index.HasValue && clipInfoList.Count > index)
                return clipInfoList[index.Value];
            return clipInfoList[UnityEngine.Random.Range(0, clipInfoList.Count)];
        }
        [Serializable]
        public class ClipInfo
        {
            [SerializeField] AudioClip _clip;
            public AudioClip Clip => _clip;
            [SoundBar, SerializeField] float _volume = 1f;
            public float Volume => _volume;
        }
    }
}
