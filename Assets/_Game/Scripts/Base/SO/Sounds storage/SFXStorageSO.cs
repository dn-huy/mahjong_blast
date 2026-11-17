using System;
using System.Collections.Generic;
using UnityEngine;

namespace Base.Sound
{
    [CreateAssetMenu(menuName = "Scriptable Objects/My Lib/SFX Storage", fileName = "SFX Storage")]
    public class SFXStorageSO : SoundStorageSO
    {
        [SerializeField] SFXInfoDictionary _soundDictionary;

        public override SoundInfo GetSoundInfo<T>(T soundType)
        {
            if (typeof(T) != typeof(SFXEnum))
                throw new Exception("Sound type invalid");
            return _soundDictionary.GetValueOrDefault((SFXEnum)(object)soundType, null);
        }

        [Serializable]
        public class SFXInfoDictionary : UnitySerializedDictionary<SFXEnum, SoundInfo> { }
    }
}