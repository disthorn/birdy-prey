using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

namespace Gmtk23
{
    public sealed class CollectibleManager : MonoBehaviour
    {
        private ObjectPool<GameObject> _pool;

        private Player.PlayerController _player;

        [SerializeField]
        private GameObject _collectiblePrefab;

        private float _cooldown = 5f;

        private void Start()
        {
            _pool = new ObjectPool<GameObject>(
                CreateCollectible,
                OnTakeCollectibleFromPool,
                OnReturnCollectibleToPool
            );

            _player = GameObject
                .FindGameObjectWithTag("Player")
                .GetComponent<Player.PlayerController>();

            DifficultyManager.Instance.DifficultyChanged += OnDifficultyChanged;
        }

        private void OnDifficultyChanged(DifficultyEventArgs args)
        {
            if (_cooldown <= 0.1f)
            {
                _cooldown = 0.1f;
                DifficultyManager.Instance.DifficultyChanged -= OnDifficultyChanged;
                return;
            }

            switch (DifficultyManager.Instance.GameDifficulty)
            {
                case GameDifficulty.Easy:
                    switch (args.Difficulty)
                    {
                        case < 0.25f:
                            return;
                        case 0.25f:
                            StartCoroutine(Appear());
                            _cooldown = 5f;
                            break;
                    }
                    break;
                case GameDifficulty.Medium:
                    switch (args.Difficulty)
                    {
                        case < 0.5f:
                            return;
                        case 0.5f:
                            StartCoroutine(Appear());
                            _cooldown = 5f;
                            break;
                    }
                    break;
                case GameDifficulty.Hard:
                    switch (args.Difficulty)
                    {
                        case < 1f:
                            return;
                        case 1f:
                            StartCoroutine(Appear());
                            _cooldown = 5f;
                            break;
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            _cooldown -= 0.1f;
        }

        private GameObject CreateCollectible()
        {
            var collectible = Instantiate(_collectiblePrefab);
            collectible.GetComponent<Collectible>().SetPool(_pool);
            return collectible;
        }

        private void OnTakeCollectibleFromPool(GameObject go)
        {
            go.SetActive(true);
        }

        private void OnReturnCollectibleToPool(GameObject go)
        {
            go.SetActive(false);
        }

        private IEnumerator Appear()
        {
            if (_player.StateMachine.State == _player.StateMachine.DeathState)
                yield break;

            var collectible = _pool.Get();

            var x = Random.Range(-8f, 8f);

            collectible.transform.position = new Vector3(x, -7, 0);

            collectible.GetComponent<Collectible>().Jump();

            yield return Helpers.GetWait(_cooldown);

            if (_player.StateMachine.State != _player.StateMachine.DeathState)
                StartCoroutine(Appear());
        }
    }
}
