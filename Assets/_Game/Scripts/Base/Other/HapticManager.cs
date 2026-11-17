using Lofelt.NiceVibrations;
using System.Threading.Tasks;

namespace Base
{
    public static class HapticManager
    {
        public static void SetHaptic(bool isOn)
        {
            HapticController.hapticsEnabled = isOn;
        }
        public static void PlayHaptic(HapticPatterns.PresetType type = HapticPatterns.PresetType.LightImpact)
        {
            HapticPatterns.PlayPreset(type);
        }
        public static async void PlayHaptic(int count, float interval, HapticPatterns.PresetType type = HapticPatterns.PresetType.LightImpact)
        {
            PlayHaptic(type);
            for (int i = 1; i < count; i++)
            {
                await Task.Delay((int)(interval * 1000));
                PlayHaptic(type);
            }
        }
    }
}
