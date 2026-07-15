using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textTimer;
    [SerializeField] private Button _timerButton;
    [SerializeField] private float _interval = 0.5f;

    private int counter = 0;
    private bool _isRunning = false;
    public Coroutine timerCorutine;

    void Start()
    {
        UpdateUI();
        _timerButton.onClick.AddListener(ToggleTimer);
    }

    private void ToggleTimer()
    {
        if (_isRunning)
        {
            StopTimer();
        }
        else
        {
            StartTimer();
        }
    }

    private void StartTimer()
    {
        if (timerCorutine == null)
        {
            _isRunning = true;
            timerCorutine = StartCoroutine(TimerRoutine());
        }
    }

    private void StopTimer()
    {
        if (_isRunning == true)
        {
            StopCoroutine(timerCorutine);
            timerCorutine = null;
            _isRunning = false;
        }
    }

    private IEnumerator TimerRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_interval);
            counter++;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        if(_textTimer != null)
        {
            _textTimer.text = counter.ToString();
        }
    }

    private void ResetTimer()
    {
        StopTimer();
        counter = 0;
        UpdateUI();
    }
}