using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class TimerComposer : MonoBehaviour
    {
        [SerializeField] private UIButtonInputReader _inputReader;
        [SerializeField] private Counter _counter;
        [SerializeField] private TextCounterView _counterView;

        private void OnEnable()
        {
            _inputReader.InputReceived += _counter.Toggle;
            _counter.CountChanged += _counterView.UpdateView;
        }

        private void OnDisable()
        {
            _inputReader.InputReceived -= _counter.Toggle;
            _counter.CountChanged -= _counterView.UpdateView;
        }
    }
}