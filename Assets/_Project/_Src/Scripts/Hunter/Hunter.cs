using System.Collections;
using CelAnimation;
using UnityEngine;

namespace Gmtk23.Hunter
{
    public sealed class Hunter : MonoBehaviour
    {
        private GameObject _playerGo;

        private bool _canShoot;

        [SerializeField]
        private float _shootCooldown;

        private Shot _shot;

        private IEnumerator Start()
        {
            _playerGo = GameObject.FindGameObjectWithTag("Player");

            _shot = GetComponentInChildren<Shot>();

            yield return Helpers.GetWait(2);

            _canShoot = true;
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

            _shot.Shoot();

            _shot.transform.position = _playerGo.transform.position;

            yield return Helpers.GetWait(_shootCooldown);

            _canShoot = true;
        }
    }
}
