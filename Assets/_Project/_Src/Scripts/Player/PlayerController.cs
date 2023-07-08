using CelAnimation;
using UnityEngine;

namespace Gmtk23.Player
{
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private PlayerData _data;

        private PlayerStateMachine _stateMachine;

        private CelAnimator _animator;

        private PlayerStats _stats;

        [SerializeField]
        private PlayerState _state;

        public Vector2 Velocity { get; private set; }

        private void Awake()
        {
            _stateMachine = new PlayerStateMachine(this, _data);
            _animator = GetComponent<CelAnimator>();
            _stats = _data.Stats;

            _state = PlayerState.Alive;
        }

        private void Update()
        {
            _stateMachine.State.Update();

            Move();

            if (_stats.lives <= 0)
            {
                _state = PlayerState.Dead;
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
                _animator.flip = Mathf.Sign(Velocity.x) == 1;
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

        public enum PlayerState
        {
            Alive,
            Dead
        }
    }
}
