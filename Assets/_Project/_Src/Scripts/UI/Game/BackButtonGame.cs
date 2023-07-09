using UnityEngine;

namespace Gmtk23
{
    public sealed class BackButtonGame : BackButton
    {
        [SerializeField]
        private FMODUnity.EventReference _reference;

        public override void OnPressed()
        {
            AudioManager.Instance.PlayOneShot(_reference);
            SceneManager.Instance.LoadScene(0);
        }
    }
}
