using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace Gmtk23
{
    public sealed class AudioManager : Singleton<AudioManager>
    {
        public Bus musicBus;
        public Bus soundBus;

        [SerializeField]
        private EventReference _music;

        private static EventInstance _musicInstance;

        private void Start()
        {
            PlayMusic();
            musicBus = RuntimeManager.GetBus("bus:/Music");
            soundBus = RuntimeManager.GetBus("bus:/Sfx");
        }

        private void PlayMusic()
        {
            _musicInstance = RuntimeManager.CreateInstance(_music);
            _musicInstance.start();
            _musicInstance.release();
        }

        private void OnDisable()
        {
            _musicInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }
}
