using System;
using UnityEngine;
using Gmtk23.Input;

namespace Gmtk23.Player
{
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private PlayerData _data;

        private BirdStateMachine _stateMachine;

        private void Awake()
        {
            _stateMachine = new BirdStateMachine(this, _data);
        }

        private void Update()
        {
            _stateMachine.State.Update();
        }

        private void FixedUpdate()
        {
            _stateMachine.State.FixedUpdate();
        }
    }
}
