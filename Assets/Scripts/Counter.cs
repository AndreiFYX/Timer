using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts
{
    public class Counter : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private float _interval = 0.5f;

        private int _count = 0;
        private bool _isRunning = false;
        private Coroutine _routine;
        private WaitForSeconds _wait;

        private void Awake()
        {
            _wait = new WaitForSeconds(_interval);
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(Toggle);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(Toggle);
        }

        public void Toggle()
        {
            if (_isRunning)
            {
                Pause();
            }
            else
            {
                Resume();
            }
        }

      private void Resume()
        {
            if (_routine != null)
                return;

            _isRunning = true;
            _routine = StartCoroutine(CountRoutine());
        }

        private void Pause()
        {
            if (!_isRunning)
                return;

            StopCoroutine(_routine);
            _routine = null;
            _isRunning= false;
        }
    
        private IEnumerator CountRoutine()
        {
            while (true)
            {
                yield return _wait;
                _count++;
                UpdateView();
            }
        }

        private void UpdateView()
        {
            if(_text != null)
            {
                _text.text = _count.ToString();
            }
        }
    }
}