using System;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Gmtk23
{
    public sealed class Collectible : MonoBehaviour
    {
        private Rigidbody2D _rb;

        private SpriteRenderer _sprite;

        private BoxCollider2D _bc;

        private IObjectPool<GameObject> _pool;

        [FormerlySerializedAs("_sound")]
        [SerializeField]
        private FMODUnity.EventReference _collectSound;

        [SerializeField]
        private FMODUnity.EventReference _jumpSound;

        public void SetPool(IObjectPool<GameObject> pool) => _pool = pool;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _sprite = GetComponent<SpriteRenderer>();
            _bc = GetComponent<BoxCollider2D>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                other.GetComponent<Player.PlayerController>().AddScore();
                OnCollected();
            }
            else if (other.CompareTag("Void"))
            {
                OnDiscarded();
            }
        }

        public void Jump()
        {
            _sprite.enabled = true;
            _bc.enabled = true;
            AudioManager.Instance.PlayOneShot(_jumpSound);
            _rb.AddForceY(Random.Range(10, 15), ForceMode2D.Impulse);
        }

        private void OnCollected()
        {
            _sprite.enabled = false;
            _bc.enabled = false;
            AudioManager.Instance.PlayOneShot(_collectSound);
            _pool.Release(gameObject);
        }

        private void OnDiscarded()
        {
            _sprite.enabled = false;
            _pool.Release(gameObject);
        }
    }
}
