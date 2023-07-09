using System;
using UnityEngine;

namespace Gmtk23
{
    public sealed class SettingsButton : MonoBehaviour
    {
        private CanvasGroup _canvasGroup;
        private CanvasGroup _settingsCanvasGroup;

        private void Awake()
        {
            _canvasGroup = GameObject.FindGameObjectWithTag("Default").GetComponent<CanvasGroup>();
            _settingsCanvasGroup = GameObject
                .FindGameObjectWithTag("Settings")
                .GetComponent<CanvasGroup>();
        }

        public void OnSettingsOpened()
        {
            _canvasGroup.alpha = 0;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            _settingsCanvasGroup.alpha = 1;
            _settingsCanvasGroup.interactable = true;
            _settingsCanvasGroup.blocksRaycasts = true;
        }
    }
}
