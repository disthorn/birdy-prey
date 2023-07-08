using System;
using Gmtk23.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Gmtk23
{
    public sealed class Score : MonoBehaviour
    {
        private Text _text;
        private PlayerController _player;

        private void Awake()
        {
            _text = GetComponent<Text>();
            _player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        }

        private void Update()
        {
            _text.text = _player.Stats.score.ToString();
        }
    }
}
