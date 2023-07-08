using Gmtk23.Input;

namespace Gmtk23.Player
{
    public sealed class BirdFlyingState : BirdState
    {
        public BirdFlyingState(
            PlayerStateMachine stateMachine,
            PlayerController controller,
            PlayerData data,
            InputManager input
        ) : base(stateMachine, controller, data, input) { }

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
