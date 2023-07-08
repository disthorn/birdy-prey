using UnityEngine;
using UnityEngine.Pool;

namespace Gmtk23.Hunter
{
    public sealed class HunterStateMachine
    {
        public HunterRifleState RifleState { get; }
        public HunterShotgunState ShotgunState { get; }
        public HunterAssaultState AssaultState { get; }

        public HunterState State { get; private set; }

        public void Init(HunterState startingState)
        {
            State = startingState;
            State.Enter();
        }

        public void ChangeState(HunterState newState)
        {
            State.Exit();
            State = newState;
            State.Enter();
        }

        public HunterStateMachine(HunterController controller, ObjectPool<GameObject> pool)
        {
            RifleState = new HunterRifleState(this, controller, pool);
            ShotgunState = new HunterShotgunState(this, controller, pool);
            AssaultState = new HunterAssaultState(this, controller, pool);

            Init(RifleState);
        }
    }
}
