using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts
{
    public class UIButtonInputReader : MonoBehaviour, IInputReader
    {
        [SerializeField] private Button _button;

        public event Action InputReceived;

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClick);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            InputReceived?.Invoke();
        }
    }
}