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
        public bool highlightActiveCard
        {
            get => LoadValue("Highlight_active_card", false);
            set => SaveValue("Highlight_active_card", value);
        }
        public bool selectPair
        {
            get => LoadValue("Select_pair", false);
            set => SaveValue("Select_pair", value);
        }
        public bool dragCard
        {
            get => LoadValue("Drag_card", false);
            set => SaveValue("Drag_card", value);
        }
        public SettingData()
        {
            HapticManager.SetHaptic(haptic);
        }
    }
}
