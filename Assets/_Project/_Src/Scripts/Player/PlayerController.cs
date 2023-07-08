using CelAnimation;
using UnityEngine;

namespace Gmtk23.Player
{
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private PlayerData _data;

        private PlayerStateMachine _stateMachine;

        public CelAnimator Animator { get; private set; }

        public PlayerStats Stats => _stats;
        private PlayerStats _stats;

        public PlayerState State { get; private set; }

        public Vector2 Velocity { get; private set; }

        private void Awake()
        {
            _stateMachine = new PlayerStateMachine(this, _data);
            Animator = GetComponent<CelAnimator>();
            _stats = _data.Stats;

            State = PlayerState.Alive;
        }

        private void Update()
        {
            _stateMachine.State.Update();

            Move();

            if (Stats.lives <= 0)
            {
                State = PlayerState.Dead;
            }
        }

        private void FixedUpdate()
        {
            _stateMachine.State.FixedUpdate();
        }

        private void Move()
        {
            transform.Translate(Velocity * Time.deltaTime);

            if (Velocity.x != 0)
                Animator.flip = Mathf.Sign(Velocity.x) == 1;
        }

        public void SetVelocity(Vector2 newVel)
        {
            Velocity = newVel;
        }

        public void SetVelocityX(float newVel)
        {
            Velocity = new Vector2(newVel, Velocity.y);
        }

        public void SetVelocityY(float newVel)
        {
            Velocity = new Vector2(Velocity.x, newVel);
        }

        public void DeductLives() => _stats.lives--;

        public void AddScore() => _stats.score++;

        public enum PlayerState
        {
            Alive,
            Dead
        }
    }
}
