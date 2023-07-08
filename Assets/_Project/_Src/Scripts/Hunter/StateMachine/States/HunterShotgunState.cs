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
    }
}
