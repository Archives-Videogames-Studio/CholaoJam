using UnityEngine;
using UnityEngine.UI;

namespace Game.Audio
{
    public class VolumeSlider : MonoBehaviour
    {
        public Slider slider;
        public MusicModulations mm;

        private void OnEnable()
        {
            slider.value = mm.currentVolume;
        }

        public void SetMasterVolume()
        {
            mm.SetVolume(slider.value);
        }

    }
}
