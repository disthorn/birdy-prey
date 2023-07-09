using UnityEngine;
using UnityEngine.UI;

namespace Gmtk23
{
    public sealed class MusicSlider : MonoBehaviour
    {
        private Slider _slider;

        private void Start()
        {
            _slider = GetComponent<Slider>();
            AudioManager.Instance.musicBus.getVolume(out var value);
            _slider.value = value;
        }
    }
}
