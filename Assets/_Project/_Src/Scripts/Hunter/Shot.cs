using System.Collections.Generic;
using CelAnimation;
using UnityEngine;
using UnityEngine.Pool;

namespace Gmtk23.Hunter
{
    public sealed class Shot : MonoBehaviour
    {
        private CelAnimator _anim;

        private SpriteRenderer _sprite;

        private BoxCollider2D _coll;

        public bool IsFiring { get; private set; }

        [SerializeField]
        private List<Collider2D> _collisions;

        private IObjectPool<GameObject> _pool;

        private float _startTime;

        private void Awake()
        {
            _anim = GetComponent<CelAnimator>();
            _sprite = GetComponent<SpriteRenderer>();
            _sprite.enabled = false;
            _coll = GetComponent<BoxCollider2D>();

            _collisions = new List<Collider2D>();
        }

        public void SetPool(IObjectPool<GameObject> pool) => _pool = pool;

        public void Shoot()
        {
            _sprite.enabled = true;
            _anim.enabled = true;
            IsFiring = true;
            _anim.Play("ShotActivate");
            _startTime = Time.time;
        }

        private void OnShot()
        {
            _coll.Overlap(_collisions);

            foreach (var coll in _collisions)
            {
                if (coll.CompareTag("Player"))
                {
                    coll.GetComponent<Player.PlayerController>().DeductLives();
                }
            }

            IsFiring = false;
            _anim.enabled = false;
            _sprite.enabled = false;

            _pool.Release(gameObject);
        }
    }
}
