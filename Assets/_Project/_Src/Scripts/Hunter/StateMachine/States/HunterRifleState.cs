using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Gmtk23.Hunter
{
    public sealed class HunterRifleState : HunterState
    {
        public HunterRifleState(
            HunterStateMachine stateMachine,
            HunterController controller,
            ObjectPool<GameObject> pool
        ) : base(stateMachine, controller, pool) { }

        public override IEnumerator Shoot()
        {
            if (_controller.Player.State == Player.PlayerController.PlayerState.Dead)
                yield break;

            Vector3 targetPos;

            var shot = _pool.Get();

            if (_controller.ShotCount == 0)
            {
                targetPos = _controller.Player.transform.position;
            }
            else
            {
                targetPos =
                    _controller.Player.transform.position
                    + (Vector3)_controller.Player.Velocity * 0.27f;
            }

            shot.transform.position = targetPos;

            shot.GetComponent<Shot>().Shoot();

            _controller.AddToShotCount();

            yield return Helpers.GetWait(_controller.ShootCooldown);

            if (_controller.Player.State != Player.PlayerController.PlayerState.Dead)
                _controller.Shoot();
        }

        public override void Enter()
        {
            base.Enter();
        }

        public override void Exit()
        {
            base.Exit();
        }
    }
}
