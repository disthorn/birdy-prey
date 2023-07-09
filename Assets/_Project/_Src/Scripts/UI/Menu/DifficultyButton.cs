using System;
using UnityEngine;

namespace Gmtk23
{
    public sealed class DifficultyButton : MonoBehaviour
    {
        [SerializeField]
        private GameDifficulty _difficulty;

        [SerializeField]
        private FMODUnity.EventReference _reference;

        public void OnGameStarted()
        {
            AudioManager.Instance.PlayOneShot(_reference);
            DifficultyManager.Instance.SetGameDifficulty(_difficulty);
            SceneManager.Instance.LoadScene(1);
        }
    }
}
