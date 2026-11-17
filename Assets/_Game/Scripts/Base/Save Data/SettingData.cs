using UnityEngine;

namespace Base
{
    public class SettingData : CustomSaveData
    {
        public bool haptic
        {
            get => ES3.Load("Haptic", FilePath, true);
            set => ES3.Save("Haptic", value, FilePath);
        }
        public bool sound
        {
            get => ES3.Load("Sound", FilePath, true);
            set => ES3.Save("Sound", value, FilePath);
        }
        public bool music
        {
            get => ES3.Load("Music", FilePath, true);
            set => ES3.Save("Music", value, FilePath);
        }
        public bool masterSound
        {
            get => ES3.Load("MasterSound", FilePath, true);
            set => ES3.Save("MasterSound", value, FilePath);
        }
        public SettingData()
        {
            HapticManager.SetHaptic(haptic);
        }
    }
}
