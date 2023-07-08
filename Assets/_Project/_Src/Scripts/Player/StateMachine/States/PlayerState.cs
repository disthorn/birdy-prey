using Gmtk23.Input;

namespace Gmtk23.Player
{
    public class PlayerState : IState
    {
        protected PlayerStateMachine _stateMachine;
        protected PlayerController _controller;
        protected PlayerData _data;
        protected InputManager _input;

        public PlayerState(
            PlayerStateMachine stateMachine,
            PlayerController controller,
            PlayerData data,
            InputManager input
        )
        {
            _stateMachine = stateMachine;
            _controller = controller;
            _data = data;
            _input = input;
        }

        public virtual void Enter() { }

        public virtual void Exit() { }

        public virtual void Update() { }

        public virtual void FixedUpdate() { }
    }
}
