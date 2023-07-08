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
            if (!(args.Difficulty > 0.4f))
                return;

            StartCoroutine(Appear());
            DifficultyManager.Instance.DifficultyChanged -= OnDifficultyChanged;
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
            if (_player.State == Player.PlayerController.PlayerState.Dead)
                yield break;

            var collectible = _pool.Get();

            var x = Random.Range(-8f, 8f);

            var cooldown = Random.Range(2, 5);

            collectible.transform.position = new Vector3(x, -7, 0);

            collectible.GetComponent<Collectible>().Jump();

            yield return Helpers.GetWait(cooldown);

            if (_player.State != Player.PlayerController.PlayerState.Dead)
                StartCoroutine(Appear());
        }
    }
}
