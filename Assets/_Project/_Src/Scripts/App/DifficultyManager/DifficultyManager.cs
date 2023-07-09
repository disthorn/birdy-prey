using System;
using System.Collections;
using UnityEngine;

namespace Gmtk23
{
    public sealed class DifficultyManager : Singleton<DifficultyManager>
    {
        [field: SerializeField]
        public float Difficulty { get; private set; }

        [field: SerializeField]
        public GameDifficulty GameDifficulty { get; private set; }

        private bool _rise;

        public delegate void DifficultyEventHandler(DifficultyEventArgs args);

        public event DifficultyEventHandler DifficultyChanged;

        public void StartDifficultyRise()
        {
            Difficulty = 0;
            StartCoroutine(CalculateDifficulty());
            _rise = true;
        }

        public void StopDifficultyRise()
        {
            Difficulty = 0;
            StopAllCoroutines();
            _rise = false;
        }

        private void OnDisable()
        {
            ResetEvent();
        }

        public void SetGameDifficulty(GameDifficulty diff)
        {
            GameDifficulty = diff;
        }

        public void ResetEvent()
        {
            DifficultyChanged = args => { };
        }

        private IEnumerator CalculateDifficulty()
        {
            yield return Helpers.GetWait(3);

            Difficulty += GameDifficulty switch
            {
                GameDifficulty.Easy => 0.05f,
                GameDifficulty.Medium => 0.1f,
                GameDifficulty.Hard => 0.2f,
                _ => throw new ArgumentOutOfRangeException()
            };

            DifficultyChanged?.Invoke(new DifficultyEventArgs(Difficulty));

            if (_rise)
            {
                StartCoroutine(CalculateDifficulty());
            }
        }
    }

    public class DifficultyEventArgs
    {
        public DifficultyEventArgs(float difficulty)
        {
            Difficulty = difficulty;
        }

        public float Difficulty;
    }

    public enum GameDifficulty
    {
        Easy,
        Medium,
        Hard
    }
}
