using TMPro;
using UnityEngine;

namespace MultiTimerProject
{
    public sealed class ValueView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _valueText;

        public void SetValueText(string value)
        {
            _valueText.text = value;
        }
    }
}
