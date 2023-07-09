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

        private int _rand;

        public override void Enter()
        {
            _controller.SetActiveData(_controller.RifleData);

            _controller.SetAmmo(_controller.ActiveData.MaxAmmo);
            _controller.SetCooldown(_controller.RifleStats.Cooldown);

            base.Enter();

            _rand = Random.Range(0, 2);
        }

        public override void Exit()
        {
            base.Exit();

            _controller.RifleStats.Cooldown = _controller.Cooldown;
        }

        public override void Update()
        {
            base.Update();

            if (_controller.Ammo != 0)
                return;

            _stateMachine.ChangeState(
                _rand == 0 ? _stateMachine.ShotgunState : _stateMachine.AssaultState
            );
        }

        public override IEnumerator Shoot()
        {
            yield return Helpers.GetWait(_controller.Cooldown);

            if (
                _controller.Player.StateMachine.State == _controller.Player.StateMachine.DeathState
                || _controller.Ammo == 0
            )
                yield break;

            _controller.SetSound(_controller.ActiveData.Sound);

            Vector3 targetPos;

            var shot = _pool.Get();

            if (_controller.ShotCount % 3 == 0)
            {
                targetPos = _controller.Player.transform.position;
            }
            else
            {
                targetPos =
                    _controller.Player.transform.position
                    + (Vector3)_controller.Player.Velocity * 0.4f;
            }

            shot.transform.position = targetPos;

            _controller.Invoke(nameof(_controller.GunshotSound), 0.4f);

            shot.GetComponent<Shot>().Shoot();

            _controller.AddToShotCount();

            _controller.SubtractAmmo();

            if (
                _controller.Player.StateMachine.State != _controller.Player.StateMachine.DeathState
                && _controller.Ammo != 0
            )
                _controller.Shoot();
        }
    }
}
