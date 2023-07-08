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
    }
}
