namespace Gmtk23
{
    public sealed class BackButtonGame : BackButton
    {
        public override void OnPressed()
        {
            SceneManager.Instance.LoadScene(0);
        }
    }
}
