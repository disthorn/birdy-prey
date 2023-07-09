using UnityEngine;

namespace Gmtk23
{
    public sealed class BackButtonDifficultySelect : BackButton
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

        public override void OnPressed()
        {
            AudioManager.Instance.PlayOneShot(_reference);
            _canvasGroup.alpha = 1;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
            _difficultySelectGroup.alpha = 0;
            _difficultySelectGroup.interactable = false;
            _difficultySelectGroup.blocksRaycasts = false;
        }
    }
}
