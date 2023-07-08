using System.Collections;
using CelAnimation;
using UnityEngine;
using UnityEngine.Pool;

namespace Gmtk23.Hunter
{
    public sealed class Hunter : MonoBehaviour
    {
        private Player.PlayerController _player;

        private bool _canShoot;

        [SerializeField]
        private float _shootCooldown;

        [SerializeField]
        private GameObject _shot;

        private ObjectPool<GameObject> _pool;

        private int _shotCount;

        private IEnumerator Start()
        {
            _player = GameObject
                .FindGameObjectWithTag("Player")
                .GetComponent<Player.PlayerController>();

            _pool = new ObjectPool<GameObject>(CreateShot, OnTakeShotFromPool, OnReturnShotToPool);

            yield return Helpers.GetWait(2);

            _canShoot = true;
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

        private void Update()
        {
            if (_canShoot)
            {
                StartCoroutine(Shoot());
            }
        }

        private IEnumerator Shoot()
        {
            _canShoot = false;
            Vector3 targetPos;

            var shot = _pool.Get();

            if (_shotCount == 0)
            {
                targetPos = _player.transform.position;
            }
            else
            {
                targetPos = _player.transform.position + (Vector3)_player.Velocity * 0.2f;
            }

            shot.transform.position = targetPos;

            shot.GetComponent<Shot>().Shoot();

            _shotCount = ++_shotCount % 3;

            yield return Helpers.GetWait(_shootCooldown);

            _canShoot = true;
        }
    }
}
