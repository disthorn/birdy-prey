using Gmtk23.Input;
using UnityEngine;

namespace Gmtk23.Player
{
    public sealed class PlayerDeathState : PlayerState
    {
        public PlayerDeathState(
            PlayerStateMachine stateMachine,
            PlayerController controller,
            PlayerData data,
            InputManager input
        ) : base(stateMachine, controller, data, input) { }

        public override void Enter()
        {
            base.Enter();

            _controller.SetVelocity(Vector2.zero);
            _controller.GetComponent<BoxCollider2D>().enabled = false;
        }
    }
}
