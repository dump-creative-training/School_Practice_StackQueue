using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Prac1
{
    public class StackSampleSceneController : MonoBehaviour
    {
        private const int Row = 9;
        private const int Column = 16;
        private const float ButtonSize = 100;
        private readonly Vector2Int NoneSelectIndex = new Vector2Int(-1, -1);

        [SerializeField] private SelectButton selectButtonPrefab;
        [SerializeField] private Transform buttonParent;
        [SerializeField] private Button backButton;

        private Stack<Vector2Int> indexStack = new Stack<Vector2Int>();
        private Vector2Int currentSelectIndex;

        private SelectButton[,] allButtons;

        void Start()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(Back);
                backButton.interactable = false;
            }
            currentSelectIndex = NoneSelectIndex;

            allButtons = new SelectButton[Column, Row];

            for (int i = 0; i < Column; i++)
            {
                for (int j = 0; j < Row; j++)
                {
                    SelectButton button = Instantiate(selectButtonPrefab, buttonParent);
                    Vector2 position = new Vector2(i * ButtonSize, j * ButtonSize);
                    button.Initialize(position);
                    allButtons[i, j] = button;
                    Vector2Int index = new Vector2Int(i, j);
                    button.OnSelect += () => SelectButton(index, true);
                }
            }
        }

        private void SelectButton(Vector2Int selectIndex, bool pushStack)
        {
            if (pushStack) indexStack.Push(currentSelectIndex);
            currentSelectIndex = selectIndex;
            for (int i = 0; i < Column; i++)
            {
                for (int j = 0; j < Row; j++)
                {
                    Vector2Int index = new Vector2Int(i, j);
                    bool isSelect = index.Equals(selectIndex);
                    allButtons[i, j].SetIsSelected(isSelect);
                }
            }
            backButton.interactable = indexStack.Count > 0;
        }

        private void Back()
        {
            if (indexStack.Count == 0) return;
            SelectButton(indexStack.Pop(), false);
        }
    }
}