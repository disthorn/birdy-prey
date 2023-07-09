using System;
using UnityEngine;

namespace Gmtk23
{
    public sealed class Context : MonoBehaviour
    {
        public void ChangeMusicVolume(float volume)
        {
            AudioManager.Instance.musicBus.setVolume(volume);
        }

        public void ChangeSoundVolume(float volume)
        {
            AudioManager.Instance.soundBus.setVolume(volume);
        }
    }
}
