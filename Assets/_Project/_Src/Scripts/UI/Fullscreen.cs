using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gmtk23
{
    public sealed class Fullscreen : Button
    {
        [SerializeField]
        private Sprite _minimizeSprite;
        private Image _image;

        protected override void Awake()
        {
            base.Awake();
            _image = GetComponent<Image>();
        }

        private void Update()
        {
            _image.overrideSprite = Screen.fullScreen ? _minimizeSprite : null;
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            ActivateFullscreen();
        }

        public void ActivateFullscreen()
        {
            Screen.fullScreen = !Screen.fullScreen;
        }
    }
}
