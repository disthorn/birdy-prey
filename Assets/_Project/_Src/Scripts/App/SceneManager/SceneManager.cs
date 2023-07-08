using UnityEngine;
using UnityEngine.SceneManagement;
using Manager = UnityEngine.SceneManagement.SceneManager;

namespace Gmtk23
{
    public sealed class SceneManager : Singleton<SceneManager>
    {
        protected override void Awake()
        {
            base.Awake();

            Manager.sceneLoaded += OnSceneLoaded;
            Manager.sceneUnloaded += OnSceneUnloaded;
        }

        private void OnSceneUnloaded(Scene scene)
        {
            DifficultyManager.Instance.StopDifficultyRise();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
        {
            Debug.Log("Scene loaded");
            DifficultyManager.Instance.StartDifficultyRise();
        }
    }
}
