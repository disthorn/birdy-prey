using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;

namespace Gmtk23.Hunter
{
    public sealed class HunterController : MonoBehaviour
    {
        public Player.PlayerController Player { get; private set; }

        [field: SerializeField]
        public HunterData ActiveData { get; private set; }

        [field: SerializeField]
        public HunterData RifleData { get; private set; }

        [field: SerializeField]
        public HunterData ShotgunData { get; private set; }

        [field: SerializeField]
        public HunterData AssaultData { get; private set; }

        [field: SerializeField]
        public float Cooldown { get; private set; }

        [SerializeField]
        private GameObject _shot;

        private ObjectPool<GameObject> _pool;

        private HunterStateMachine _stateMachine;

        public HunterData.HunterStats RifleStats;
        public HunterData.HunterStats ShotgunStats;
        public HunterData.HunterStats AssaultStats;

        [field: SerializeField]
        public int Ammo { get; private set; }

        public int ShotCount { get; private set; }

        public FMODUnity.EventReference Sound { get; private set; }

        private void Awake()
        {
            RifleStats = RifleData.Stats;
            ShotgunStats = ShotgunData.Stats;
            AssaultStats = AssaultData.Stats;

            _pool = new ObjectPool<GameObject>(CreateShot, OnTakeShotFromPool, OnReturnShotToPool);

            _stateMachine = new HunterStateMachine(this, _pool);
        }

        private void Start()
        {
            Player = GameObject
                .FindGameObjectWithTag("Player")
                .GetComponent<Player.PlayerController>();

            DifficultyManager.Instance.DifficultyChanged += CalculateCooldown;
        }

        public void HitPlayer(IEnumerable<Collider2D> collisions)
        {
            if (collisions.Any(coll => coll.CompareTag("Player")))
            {
                Player.DeductLives();
            }
        }

        public void GunshotSound()
        {
            AudioManager.Instance.PlayOneShot(Sound);
        }

        private void CalculateCooldown(DifficultyEventArgs args)
        {
            if (Cooldown <= 0.1f)
            {
                Cooldown = 0.1f;
            }

            Cooldown -= ActiveData.DifficultyMultiplier;
        }

        private void Update()
        {
            _stateMachine.State.Update();
        }

        private GameObject CreateShot()
        {
            var shot = Instantiate(_shot);
            shot.GetComponent<Shot>().SetPool(_pool);
            return shot;
        }

        private void OnTakeShotFromPool(GameObject go)
        {
            go.SetActive(true);
        }

        private void OnReturnShotToPool(GameObject go)
        {
            go.SetActive(false);
        }

        public void Shoot()
        {
            StartCoroutine(_stateMachine.State.Shoot());
        }

        public void SetActiveData(HunterData data) => ActiveData = data;

        public void AddToShotCount() => ShotCount++;

        public void ResetShotCount() => ShotCount = 0;

        public void SubtractAmmo() => Ammo--;

        public void SubtractAmmo(int amount) => Ammo -= amount;

        public void SetAmmo(int ammo) => Ammo = ammo;

        public void SetCooldown(float cooldown) => Cooldown = cooldown;

        public void SetSound(FMODUnity.EventReference sound) => Sound = sound;
    }
}
