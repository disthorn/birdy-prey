using Gmtk23.Input;

namespace Gmtk23.Player
{
    public class BirdState : IState
    {
        protected BirdStateMachine _stateMachine;
        protected PlayerController _controller;
        protected PlayerData _data;
        protected InputManager _input;

        public BirdState(
            BirdStateMachine stateMachine,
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

    public interface IState
    {
        public void Enter();

        public void Exit();

        public void Update();

        public void FixedUpdate();
    }
}
