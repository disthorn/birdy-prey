using Gmtk23.Input;

namespace Gmtk23.Player
{
    public sealed class BirdFlyingState : BirdState
    {
        public BirdFlyingState(
            BirdStateMachine stateMachine,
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
            _controller.transform.Translate(_input.MoveInputNorm * (0.01f * _data.MoveSpeed));
        }
    }
}
