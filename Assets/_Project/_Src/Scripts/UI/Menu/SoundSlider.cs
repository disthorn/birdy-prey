using System;
using UnityEngine;
using UnityEngine.UI;

namespace Gmtk23
{
    public sealed class SoundSlider : MonoBehaviour
    {
        private Slider _slider;

        private void Start()
        {
            _slider = GetComponent<Slider>();
            AudioManager.Instance.soundBus.getVolume(out var value);
            _slider.value = value;
        }
    }
}
