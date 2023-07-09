using UnityEngine;

namespace Gmtk23
{
    public sealed class BackButtonSettings : BackButton
    {
        private CanvasGroup _canvasGroup;
        private CanvasGroup _settingsCanvasGroup;

        [SerializeField]
        private FMODUnity.EventReference _reference;

        private void Awake()
        {
            _canvasGroup = GameObject.FindGameObjectWithTag("Default").GetComponent<CanvasGroup>();
            _settingsCanvasGroup = GameObject
                .FindGameObjectWithTag("Settings")
                .GetComponent<CanvasGroup>();
        }

        public override void OnPressed()
        {
            AudioManager.Instance.PlayOneShot(_reference);
            _canvasGroup.alpha = 1;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
            _settingsCanvasGroup.alpha = 0;
            _settingsCanvasGroup.interactable = false;
            _settingsCanvasGroup.blocksRaycasts = false;
        }
    }
}
