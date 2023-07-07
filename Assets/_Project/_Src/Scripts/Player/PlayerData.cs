using UnityEngine;

namespace Gmtk23.Player
{
    [CreateAssetMenu(fileName = "new_player_data", menuName = "Player Data", order = 0)]
    public sealed class PlayerData : ScriptableObject
    {
        [field: SerializeField]
        public int MoveSpeed { get; private set; }
    }
}
