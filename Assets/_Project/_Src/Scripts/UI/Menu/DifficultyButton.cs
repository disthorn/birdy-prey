using System;
using UnityEngine;

namespace Gmtk23
{
    public sealed class DifficultyButton : MonoBehaviour
    {
        [SerializeField]
        private GameDifficulty _difficulty;

        public void OnGameStarted()
        {
            DifficultyManager.Instance.SetGameDifficulty(_difficulty);
            SceneManager.Instance.LoadScene(1);
        }
    }
}
