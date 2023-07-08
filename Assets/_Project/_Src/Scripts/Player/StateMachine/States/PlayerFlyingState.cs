using Gmtk23.Input;

namespace Gmtk23.Player
{
    public sealed class PlayerFlyingState : PlayerState
    {
        public PlayerFlyingState(
            PlayerStateMachine stateMachine,
            PlayerController controller,
            PlayerData data,
            InputManager input
        ) : base(stateMachine, controller, data, input) { }

        public override void Update()
        {
            base.Update();

            if (_controller.Stats.lives == 0)
            {
                _stateMachine.ChangeState(_stateMachine.DeathState);
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            Move();
        }

        private void Move()
        {
            _controller.SetVelocity(_input.MoveInputNorm * _data.MoveSpeed);
        }
    }
}
