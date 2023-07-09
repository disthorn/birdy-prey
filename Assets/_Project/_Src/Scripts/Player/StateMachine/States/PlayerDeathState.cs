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

        private GameObject _tryAgain;

        public override void Enter()
        {
            base.Enter();

            _tryAgain = GameObject.FindGameObjectWithTag("Tryagain");

            _controller.DeathSound();

            _controller.Animator.Play("BirdDeath");

            _controller.SetVelocity(Vector2.zero);
            _controller.SetVelocityY(10);
            _controller.GetComponent<BoxCollider2D>().enabled = false;

            _controller.Sprite.sortingOrder = -51;
        }

        public override void Update()
        {
            base.Update();

            _tryAgain.transform.position = Vector3.MoveTowards(
                _tryAgain.transform.position,
                Vector3.zero,
                5 * Time.deltaTime
            );

            _controller.AddVelocityY(-0.2f);
        }
    }
}
