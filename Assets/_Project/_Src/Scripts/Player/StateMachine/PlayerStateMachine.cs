namespace Gmtk23.Player
{
    public sealed class PlayerStateMachine
    {
        public BirdFlyingState FlyingState { get; }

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

        public PlayerStateMachine(PlayerController controller, PlayerData data)
        {
            FlyingState = new BirdFlyingState(this, controller, data, Input.InputManager.Instance);

            Init(FlyingState);
        }
    }
}
