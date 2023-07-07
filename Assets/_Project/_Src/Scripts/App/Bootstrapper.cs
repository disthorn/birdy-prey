using UnityEngine;

namespace Gmtk23
{
    public static class Bootstrapper
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Execute() =>
            Object.DontDestroyOnLoad(Object.Instantiate(Resources.Load("App")));
    }
}
