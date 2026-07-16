using TMPro;
using UnityEngine;

namespace Assets.Scripts
{
    public class TextCounterView : MonoBehaviour, ICounterView
    {
        [SerializeField] private TextMeshProUGUI _text;
        public void UpdateView(int count)
        {
            if (_text != null)
            {
                _text.text = count.ToString();
            }
        }       
    }
}