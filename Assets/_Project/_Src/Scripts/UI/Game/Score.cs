using System;
using Gmtk23.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gmtk23
{
    public sealed class Score : MonoBehaviour
    {
        private PlayerController _player;
        private TMP_Text _text;

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
            _player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        }

        private void Update()
        {
            _text.text = _player.Stats.score.ToString();
        }
    }
}
