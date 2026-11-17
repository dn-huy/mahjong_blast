using System;
using System.Collections.Generic;
using UnityEngine;

namespace Base.Sound
{
    [CreateAssetMenu(menuName = "Scriptable Objects/My Lib/Music Storage", fileName = "Music Storage")]
    public class MusicStorageSO : SoundStorageSO
    {
        [SerializeField] MusicInfoDictionary _musicDictionary;
        public override SoundInfo GetSoundInfo<T>(T soundType)
        {
            if (typeof(T) != typeof(MusicEnum))
                throw new Exception("Sound type invalid");
            return _musicDictionary.GetValueOrDefault((MusicEnum)(object)soundType, null);
        }

        [Serializable]
        public class MusicInfoDictionary : UnitySerializedDictionary<MusicEnum, SoundInfo> { }
    }
}
