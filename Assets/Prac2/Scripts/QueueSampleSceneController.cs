using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Prac2
{
    public class QueueSampleSceneController : MonoBehaviour
    {
        [SerializeField] private ToastUI toastUI;
        [SerializeField] private SelectButton[] buttons;
        private CancellationTokenSource cts;
        private Queue<string> messageQueue = new Queue<string>();

        private void Start()
        {
            if (toastUI != null)
            {
                toastUI.Initialize();
            }

            foreach (SelectButton button in buttons)
            {
                button.Initialize();
                button.OnSelect += Select;
            }
        }

        private void Select(string message)
        {
            string displayText = message + " is Selected";
            bool shouldPlay = messageQueue.Count == 0;
            messageQueue.Enqueue(displayText);
            if (!shouldPlay) return;
            _ = ShowMessageAsync();
        }

        private async Task ShowMessageAsync()
        {
            if (messageQueue.Count == 0) return;
            cts?.Cancel();
            cts?.Dispose();
            cts = new CancellationTokenSource();
            await toastUI.ShowMessageAsync(messageQueue.Peek(), cts.Token);
            messageQueue.Dequeue();
            _ = ShowMessageAsync();
        }

        private void OnDestroy()
        {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }
    }
}