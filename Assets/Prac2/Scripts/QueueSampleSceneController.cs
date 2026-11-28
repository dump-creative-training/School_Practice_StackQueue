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
            _ = ShowMessageAsync(displayText);
        }

        private async Task ShowMessageAsync(string displayText)
        {
            cts?.Cancel();
            cts?.Dispose();
            cts = new CancellationTokenSource();
            await toastUI.ShowMessageAsync(displayText, cts.Token);
        }

        private void OnDestroy()
        {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }
    }
}