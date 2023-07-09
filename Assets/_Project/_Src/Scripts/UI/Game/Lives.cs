using System.Collections.Generic;
using System.Linq;
using Gmtk23.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Gmtk23
{
    public sealed class Lives : MonoBehaviour
    {
        private Image _image;
        private PlayerController _player;

        [SerializeField]
        private Sprite _lifeOutSprite;

        [SerializeField]
        private List<Image> _images = new();

        [SerializeField]
        private List<Image> _disabledImages = new();

        private void Awake()
        {
            _images = GetComponentsInChildren<Image>().ToList();
            foreach (var image in _images)
            {
                image.enabled = false;
            }
        }

        private void Start()
        {
            _player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
            switch (_player.Stats.lives)
            {
                case 5:
                    for (var i = 0; i < _player.Stats.lives; i++)
                    {
                        _images[i].enabled = true;
                    }
                    break;
                case 4:
                    for (var i = 0; i < _player.Stats.lives; i++)
                    {
                        _images[i].enabled = true;
                    }
                    break;
                case 3:
                    for (var i = 0; i < _player.Stats.lives; i++)
                    {
                        _images[i].enabled = true;
                    }
                    break;
            }

            var selected = _images.Where(i => !i.enabled).ToList();
            _images = _images.Except(selected).ToList();
            _disabledImages.AddRange(selected);
        }

        private void Update()
        {
            switch (_images.Count)
            {
                case 5:
                    switch (_player.Stats.lives)
                    {
                        case 4:
                            _images[0].sprite = _lifeOutSprite;
                            break;
                        case 3:
                            _images[0].sprite = _lifeOutSprite;
                            _images[1].sprite = _lifeOutSprite;
                            break;
                        case 2:
                            _images[0].sprite = _lifeOutSprite;
                            _images[1].sprite = _lifeOutSprite;
                            _images[2].sprite = _lifeOutSprite;
                            break;
                        case 1:
                            _images[0].sprite = _lifeOutSprite;
                            _images[1].sprite = _lifeOutSprite;
                            _images[2].sprite = _lifeOutSprite;
                            _images[3].sprite = _lifeOutSprite;
                            break;
                        case 0:
                            _images[0].sprite = _lifeOutSprite;
                            _images[1].sprite = _lifeOutSprite;
                            _images[2].sprite = _lifeOutSprite;
                            _images[3].sprite = _lifeOutSprite;
                            _images[4].sprite = _lifeOutSprite;
                            break;
                    }
                    break;
                case 4:
                    switch (_player.Stats.lives)
                    {
                        case 3:
                            _images[0].sprite = _lifeOutSprite;
                            break;
                        case 2:
                            _images[0].sprite = _lifeOutSprite;
                            _images[1].sprite = _lifeOutSprite;
                            break;
                        case 1:
                            _images[0].sprite = _lifeOutSprite;
                            _images[1].sprite = _lifeOutSprite;
                            _images[2].sprite = _lifeOutSprite;
                            break;
                        case 0:
                            _images[0].sprite = _lifeOutSprite;
                            _images[1].sprite = _lifeOutSprite;
                            _images[2].sprite = _lifeOutSprite;
                            _images[3].sprite = _lifeOutSprite;
                            break;
                    }
                    break;
                case 3:
                    switch (_player.Stats.lives)
                    {
                        case 2:
                            _images[0].sprite = _lifeOutSprite;
                            break;
                        case 1:
                            _images[0].sprite = _lifeOutSprite;
                            _images[1].sprite = _lifeOutSprite;
                            break;
                        case 0:
                            _images[0].sprite = _lifeOutSprite;
                            _images[1].sprite = _lifeOutSprite;
                            _images[2].sprite = _lifeOutSprite;
                            break;
                    }
                    break;
            }
        }
    }
}
