using CelAnimation;
using UnityEngine;

namespace Gmtk23.Player
{
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private PlayerData _data;

        private BirdStateMachine _stateMachine;

        private CelAnimator _animator;

        public Vector2 Velocity { get; private set; }

        private void Awake()
        {
            _stateMachine = new BirdStateMachine(this, _data);
            _animator = GetComponent<CelAnimator>();
        }

        private void Update()
        {
            _stateMachine.State.Update();

            Move();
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
    }
}
