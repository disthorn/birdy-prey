using UnityEngine;

namespace Gmtk23
{
    public sealed class BackgroundScroll : MonoBehaviour
    {
        [SerializeField]
        private float _x;

        private void Update()
        {
            transform.position += new Vector3(_x * Time.deltaTime, 0);

            if (transform.position.x <= -20f)
            {
                transform.position = new Vector3(20, 0);
            }
        }
    }
}
