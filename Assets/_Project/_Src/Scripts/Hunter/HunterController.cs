using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Gmtk23.Hunter
{
    public sealed class HunterController : MonoBehaviour
    {
        public Player.PlayerController Player { get; private set; }

        [field: SerializeField]
        public float ShootCooldown { get; private set; }

        [SerializeField]
        private GameObject _shot;

        private ObjectPool<GameObject> _pool;

        private HunterStateMachine _stateMachine;

        public int ShotCount { get; private set; }

        private IEnumerator Start()
        {
            Player = GameObject
                .FindGameObjectWithTag("Player")
                .GetComponent<Player.PlayerController>();

            _pool = new ObjectPool<GameObject>(CreateShot, OnTakeShotFromPool, OnReturnShotToPool);

            _stateMachine = new HunterStateMachine(this, _pool);

            yield return Helpers.GetWait(2);

            StartCoroutine(_stateMachine.State.Shoot());
        }

        private GameObject CreateShot()
        {
            var shot = Instantiate(_shot);
            shot.GetComponent<Shot>().SetPool(_pool);
            return shot;
        }

        private void OnTakeShotFromPool(GameObject go)
        {
            go.SetActive(true);
        }

        private void OnReturnShotToPool(GameObject go)
        {
            go.SetActive(false);
        }

        public void Shoot()
        {
            StartCoroutine(_stateMachine.State.Shoot());
        }

        public void AddToShotCount() => ShotCount = ++ShotCount % 3;
    }
}
