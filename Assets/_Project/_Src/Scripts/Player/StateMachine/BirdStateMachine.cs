namespace Gmtk23.Player
{
    public sealed class BirdStateMachine
    {
        public BirdFlyingState FlyingState { get; private set; }

        public IState State { get; private set; }

        public void Init(IState startingState)
        {
            State = startingState;
            State.Enter();
        }

        public void ChangeState(IState newState)
        {
            State.Exit();
            State = newState;
            State.Enter();
        }

        public BirdStateMachine(PlayerController controller, PlayerData data)
        {
            FlyingState = new BirdFlyingState(this, controller, data, Input.InputManager.Instance);

            Init(FlyingState);
        }
    }
}
