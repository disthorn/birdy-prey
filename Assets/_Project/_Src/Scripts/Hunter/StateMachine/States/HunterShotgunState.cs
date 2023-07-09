using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Gmtk23.Hunter
{
    public sealed class HunterShotgunState : HunterState
    {
        public HunterShotgunState(
            HunterStateMachine stateMachine,
            HunterController controller,
            ObjectPool<GameObject> pool
        ) : base(stateMachine, controller, pool) { }

        public override void Enter()
        {
            _controller.SetActiveData(_controller.ShotgunData);

            _controller.SetAmmo(_controller.ActiveData.MaxAmmo);
            _controller.SetCooldown(_controller.ShotgunStats.Cooldown);

            base.Enter();
        }

        public override void Exit()
        {
            base.Exit();

            _controller.ShotgunStats.Cooldown = _controller.Cooldown;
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
            yield return Helpers.GetWait(_controller.Cooldown);

            if (
                _controller.Player.StateMachine.State == _controller.Player.StateMachine.DeathState
                || _controller.Ammo == 0
            )
                yield break;

            _controller.SetSound(_controller.ActiveData.Sound);

            var shotAmount = 8;

            var targetPos = new Vector3[shotAmount];
            var shots = new GameObject[shotAmount];

            _controller.Invoke(nameof(_controller.GunshotSound), 0.3f);

            shots[0] = _pool.Get();
            shots[0].transform.position = _controller.Player.transform.position;
            shots[0].GetComponent<Shot>().Shoot();

            for (var i = 1; i < shotAmount; i++)
            {
                shots[i] = _pool.Get();

                var workspace = new Vector3(Random.Range(-3, 3), Random.Range(-3, 3), 0);
                targetPos[i] = _controller.Player.transform.position + workspace;
                shots[i].transform.position = targetPos[i];
                shots[i].GetComponent<Shot>().Shoot();
            }

            _controller.SubtractAmmo(shotAmount);

            if (
                _controller.Player.StateMachine.State != _controller.Player.StateMachine.DeathState
                && _controller.Ammo != 0
            )
                _controller.Shoot();
        }
    }
}
