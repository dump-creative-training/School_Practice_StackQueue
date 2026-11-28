using System;
using UnityEngine;
using UnityEngine.UI;

namespace Prac1
{
    public class SelectButton : MonoBehaviour
    {
        public event Action OnSelect;

        [SerializeField] private Button button;

        [SerializeField] private Color normalColor;
        [SerializeField] private Color selectedColor;

        public void Initialize(Vector2 position)
        {
            button.image.rectTransform.anchoredPosition = position;
            SetIsSelected(false);
            button.onClick.AddListener(Select);
        }

        public void SetIsSelected(bool isSelected)
        {
            button.image.color = isSelected ? selectedColor : normalColor;
            button.interactable = !isSelected;
        }
        private void Select()
        {
            OnSelect?.Invoke();
        }
    }
}