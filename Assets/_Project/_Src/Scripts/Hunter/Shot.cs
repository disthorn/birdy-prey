using System;
using CelAnimation;
using UnityEngine;

namespace Gmtk23.Hunter
{
    public sealed class Shot : MonoBehaviour
    {
        private CelAnimator _anim;

        private SpriteRenderer _sprite;

        private void Awake()
        {
            _anim = GetComponent<CelAnimator>();
            _sprite = GetComponent<SpriteRenderer>();
            _sprite.enabled = false;
        }

        public void Shoot()
        {
            _sprite.enabled = true;
            _anim.Play("ShotActivate");
        }

        private void OnShot()
        {
            _sprite.enabled = false;
            Debug.Log("Was shot!");
        }
    }
}
