using System;
using UnityEngine;

namespace Base.Sound
{
    public abstract class SoundStorageSO : ScriptableObject
    {
        public abstract SoundInfo GetSoundInfo<T>(T soundType) where T : Enum;
    }
}
