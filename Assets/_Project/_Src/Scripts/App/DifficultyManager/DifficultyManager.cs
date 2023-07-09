using System;
using System.Collections;
using UnityEngine;

namespace Gmtk23
{
    public sealed class DifficultyManager : Singleton<DifficultyManager>
    {
        [field: SerializeField]
        public float Difficulty { get; private set; }

        private bool _rise;

        public delegate void DifficultyEventHandler(DifficultyEventArgs args);

        public event DifficultyEventHandler DifficultyChanged;

        public void StartDifficultyRise()
        {
            StartCoroutine(CalculateDifficulty());
            _rise = true;
        }

        public void StopDifficultyRise()
        {
            StopAllCoroutines();
            _rise = false;
        }

        private void OnDisable()
        {
            ResetEvent();
        }

        public void ResetEvent()
        {
            DifficultyChanged = args => { };
        }

        private IEnumerator CalculateDifficulty()
        {
            yield return Helpers.GetWait(3);

            Difficulty += 0.1f;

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
