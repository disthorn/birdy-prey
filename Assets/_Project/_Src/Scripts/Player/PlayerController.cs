using System;
using System.Collections;
using CelAnimation;
using UnityEngine;

namespace Gmtk23.Player
{
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private PlayerData _data;

        public PlayerStateMachine StateMachine { get; private set; }

        public CelAnimator Animator { get; private set; }

        public PlayerStats Stats => _stats;
        private PlayerStats _stats;

        public PlayerState State { get; private set; }

        public Vector2 Velocity => _velocity;
        private Vector2 _velocity;

        private PlayerCollision _coll;

        private bool _canTakeDamage = true;

        private void Awake()
        {
            StateMachine = new PlayerStateMachine(this, _data);
            Animator = GetComponent<CelAnimator>();
            _stats = _data.Stats;
            _coll = GetComponent<PlayerCollision>();

            _stats.lives = DifficultyManager.Instance.GameDifficulty switch
            {
                GameDifficulty.Easy => 5,
                GameDifficulty.Medium => 4,
                GameDifficulty.Hard => 3,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private void Update()
        {
            StateMachine.State.Update();

            if (_stats.lives < 0)
                _stats.lives = 0;

            Move();
        }

        private void Move()
        {
            _coll.Horizontal(ref _velocity);

            if (Velocity.y != 0)
                _coll.Vertical(ref _velocity);

            transform.Translate(Velocity * Time.deltaTime);

            if (Velocity.x != 0)
                Animator.flip = Mathf.Sign(Velocity.x) == 1;
        }

        public void SetVelocity(Vector2 newVel)
        {
            _velocity = newVel;
        }

        public void SetVelocityX(float newVel)
        {
            _velocity = new Vector2(newVel, Velocity.y);
        }

        public void SetVelocityY(float newVel)
        {
            _velocity = new Vector2(Velocity.x, newVel);
        }

        public void DeductLives()
        {
            if (!_canTakeDamage)
                return;

            StartCoroutine(TakeDamage());
            _stats.lives--;
        }

        private IEnumerator TakeDamage()
        {
            _canTakeDamage = false;
            yield return Helpers.GetWait(0.5f);
            _canTakeDamage = true;
        }

        public void AddScore() => _stats.score++;
    }
}
