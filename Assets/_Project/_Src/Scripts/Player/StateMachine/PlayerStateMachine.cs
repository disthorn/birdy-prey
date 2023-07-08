namespace Gmtk23.Player
{
    public sealed class PlayerStateMachine
    {
        public PlayerFlyingState FlyingState { get; }
        public PlayerDeathState DeathState { get; }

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
            var input = Input.InputManager.Instance;

            FlyingState = new PlayerFlyingState(this, controller, data, input);
            DeathState = new PlayerDeathState(this, controller, data, input);

            Init(FlyingState);
        }
    }
}
