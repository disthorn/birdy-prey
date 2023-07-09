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

        [SerializeField]
        private EventReference _ambiance;

        private static EventInstance _musicInstance;

        private static EventInstance _ambInstance;

        private void Start()
        {
            PlayMusic();
            PlayAmbiance();
            musicBus = RuntimeManager.GetBus("bus:/Music");
            soundBus = RuntimeManager.GetBus("bus:/Sfx");

            musicBus.setVolume(0.25f);
            soundBus.setVolume(0.5f);
        }

        private void PlayAmbiance()
        {
            _ambInstance = RuntimeManager.CreateInstance(_ambiance);
            _ambInstance.start();
            _ambInstance.release();
        }

        private void PlayMusic()
        {
            _musicInstance = RuntimeManager.CreateInstance(_music);
            _musicInstance.start();
            _musicInstance.release();
        }

        public void PlayOneShot(EventReference reference)
        {
            RuntimeManager.PlayOneShot(reference);
        }

        private void OnDisable()
        {
            _musicInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }
}
