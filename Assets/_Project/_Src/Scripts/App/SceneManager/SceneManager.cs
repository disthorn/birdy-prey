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

        public void LoadScene(int index)
        {
            Manager.LoadScene(index);
        }

        private void OnSceneUnloaded(Scene scene)
        {
            DifficultyManager.Instance.StopDifficultyRise();
            DifficultyManager.Instance.ResetEvent();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
        {
            if (scene.buildIndex == 1)
            {
                DifficultyManager.Instance.StartDifficultyRise();
            }
            else
            {
                DifficultyManager.Instance.StopDifficultyRise();
                DifficultyManager.Instance.ResetEvent();
            }
        }
    }
}
