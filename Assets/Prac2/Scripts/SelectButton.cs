using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Prac2
{
    public class SelectButton : MonoBehaviour
    {
        public event Action<string> OnSelect;
        [SerializeField] private Button button;
        [SerializeField] private string message;
        [SerializeField] private TextMeshProUGUI label;

        public void Initialize()
        {
            if (label != null)
            {
                label.SetText(message);
            }
            if (button != null)
            {
                button.onClick.AddListener(() => OnSelect?.Invoke(message));
            }
        }
    }
}