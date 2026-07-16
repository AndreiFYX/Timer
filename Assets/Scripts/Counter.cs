using System;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class Counter : MonoBehaviour
    {
        [SerializeField] private float _interval = 0.5f;

        private int _count = 0;
        private bool _isRunning = false;
        private Coroutine _routine;
        private WaitForSeconds _wait;

        public event Action<int> CountChanged;

        private void Awake()
        {
            _wait = new WaitForSeconds(_interval);
        }

        public void Toggle()
        {
            if (_isRunning)
            {
                Stop();
            }
            else
            {
                Start();
            }
        }

        public void Start()
        {
            if (_routine != null)
                return;

            _isRunning = true;
            _routine = StartCoroutine(CountRoutine());
        }

        public void Stop()
        {
            if (!_isRunning)
                return;

            StopCoroutine(_routine);
            _routine = null;
            _isRunning = false;
        }
    
        private IEnumerator CountRoutine()
        {
            while (true)
            {
                yield return _wait;
                _count++;
                CountChanged?.Invoke(_count);
            }
        }
    }
}