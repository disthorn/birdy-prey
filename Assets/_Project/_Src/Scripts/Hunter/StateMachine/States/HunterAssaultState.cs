using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Gmtk23.Hunter
{
    public sealed class HunterAssaultState : HunterState
    {
        public HunterAssaultState(
            HunterStateMachine stateMachine,
            HunterController controller,
            ObjectPool<GameObject> pool
        ) : base(stateMachine, controller, pool) { }

        public override void Enter()
        {
            _controller.SetActiveData(_controller.AssaultData);

            _controller.SetAmmo(_controller.ActiveData.MaxAmmo);
            _controller.SetCooldown(_controller.AssaultStats.Cooldown);

            base.Enter();
        }

        public override void Exit()
        {
            base.Exit();

            _controller.AssaultStats.Cooldown = _controller.Cooldown;
        }

        public override void Update()
        {
            base.Update();

            if (_controller.Ammo == 0)
            {
                _stateMachine.ChangeState(_stateMachine.RifleState);
            }
        }

        public override IEnumerator Shoot()
        {
            switch (_controller.ShotCount)
            {
                case < 3:
                    yield return Helpers.GetWait(_controller.Cooldown * 3);
                    break;
                case > 3:
                    yield return Helpers.GetWait(_controller.Cooldown);
                    break;
            }

            if (
                _controller.Player.StateMachine.State == _controller.Player.StateMachine.DeathState
                || _controller.Ammo == 0
            )
                yield break;

            _controller.SetSound(_controller.ActiveData.Sound);

            if (_controller.ShotCount < 3)
            {
                var playerTransform = _controller.Player.transform.position;
                var targetPos = new Vector3[3];
                var shots = new GameObject[3];
                targetPos[0] = playerTransform;
                targetPos[1] = playerTransform + (Vector3)_controller.Player.Velocity * 0.2f;
                targetPos[2] = playerTransform + (Vector3)_controller.Player.Velocity * 0.4f;

                for (var i = 0; i < shots.Length; i++)
                {
                    shots[i] = _pool.Get();
                    shots[i].transform.position = targetPos[i];
                    _controller.Invoke(nameof(_controller.GunshotSound), 0.4f);
                    shots[i].GetComponent<Shot>().Shoot();
                    _controller.SubtractAmmo();
                    yield return Helpers.GetWait(0.1f);
                }
            }
            else
            {
                var targetPos = _controller.Player.transform.position;

                var shot = _pool.Get();

                shot.transform.position = targetPos;

                _controller.Invoke(nameof(_controller.GunshotSound), 0.2f);

                shot.GetComponent<Shot>().Shoot();

                _controller.SubtractAmmo();
            }

            _controller.AddToShotCount();

            if (_controller.ShotCount == 3)
                yield return Helpers.GetWait(0.5f);

            if (
                _controller.Player.StateMachine.State != _controller.Player.StateMachine.DeathState
                && _controller.Ammo != 0
            )
                _controller.Shoot();
        }
    }
}
