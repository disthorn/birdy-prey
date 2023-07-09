using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Gmtk23.Hunter
{
    public class HunterState : IState
    {
        protected HunterStateMachine _stateMachine;
        protected HunterController _controller;
        protected ObjectPool<GameObject> _pool;

        public HunterState(
            HunterStateMachine stateMachine,
            HunterController controller,
            ObjectPool<GameObject> pool
        )
        {
            _stateMachine = stateMachine;
            _controller = controller;
            _pool = pool;
        }

        public virtual IEnumerator Shoot()
        {
            yield return null;
        }

        public virtual void Enter()
        {
            _controller.ResetShotCount();
            _controller.StartCoroutine(Shoot());
        }

        public virtual void Exit() { }

        public virtual void Update() { }

        public virtual void FixedUpdate() { }
    }
}
