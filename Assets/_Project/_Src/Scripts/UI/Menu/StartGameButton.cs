using UnityEngine;
using UnityEngine.UI;

namespace Gmtk23
{
    public sealed class StartGameButton : MonoBehaviour
    {
        public void OnGameStarted()
        {
            SceneManager.Instance.LoadScene(1);
        }
    }
}
