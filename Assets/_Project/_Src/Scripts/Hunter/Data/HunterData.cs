using UnityEngine;

namespace Gmtk23.Hunter
{
    [CreateAssetMenu(fileName = "new_hunter_data", menuName = "Hunter Data", order = 0)]
    public sealed class HunterData : ScriptableObject
    {
        [field: SerializeField]
        public int MaxAmmo { get; private set; }

        [field: SerializeField]
        public float DifficultyMultiplier { get; private set; }

        [field: SerializeField]
        public HunterStats Stats { get; private set; }

        [field: SerializeField]
        public FMODUnity.EventReference Sound { get; private set; }

        [System.Serializable]
        public struct HunterStats
        {
            public float Cooldown;
        }
    }
}
