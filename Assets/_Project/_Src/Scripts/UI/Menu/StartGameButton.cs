using UnityEngine;
using UnityEngine.UI;

namespace Gmtk23
{
    public sealed class StartGameButton : MonoBehaviour
    {
        private CanvasGroup _canvasGroup;
        private CanvasGroup _difficultySelectGroup;

        [SerializeField]
        private FMODUnity.EventReference _reference;

        private void Awake()
        {
            _canvasGroup = GameObject.FindGameObjectWithTag("Default").GetComponent<CanvasGroup>();
            _difficultySelectGroup = GameObject
                .FindGameObjectWithTag("DifficultySelect")
                .GetComponent<CanvasGroup>();
        }

        public void OnGameStarted()
        {
            AudioManager.Instance.PlayOneShot(_reference);
            _canvasGroup.alpha = 0;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            _difficultySelectGroup.alpha = 1;
            _difficultySelectGroup.interactable = true;
            _difficultySelectGroup.blocksRaycasts = true;
        }
    }
}
