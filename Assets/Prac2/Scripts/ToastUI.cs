using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class ToastUI : MonoBehaviour
{
    private readonly Vector2 HidePos = new Vector2(0, 100);
    private readonly Vector2 ShowPos = new Vector2(0, 0);
    private const float AnimationTime = 0.3f;
    private const float ShowTime = 2f;

    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private TextMeshProUGUI messageText;

    public void Initialize()
    {
        if (!IsValid()) return;
        messageText.SetText(string.Empty);
        rectTransform.anchoredPosition = HidePos;
    }

    public async Task ShowMessageAsync(string message, CancellationToken token)
    {
        if (!IsValid()) return;
        messageText.SetText(message);
        await AnimationAsync(HidePos, ShowPos, token);
        await Delay(token);
        await AnimationAsync(ShowPos, HidePos, token);
    }

    private async Task AnimationAsync(Vector2 startPos, Vector2 endPos, CancellationToken token)
    {
        float timer = 0;
        while (timer < AnimationTime)
        {
            timer += Time.deltaTime;
            float t = timer / AnimationTime;
            Vector2 targetPos = Vector2.Lerp(startPos, endPos, t);
            rectTransform.anchoredPosition = targetPos;
            await Task.Yield();
            token.ThrowIfCancellationRequested();
        }
    }

    private async Task Delay(CancellationToken token)
    {
        float timer = 0;
        while (timer < ShowTime)
        {
            await Task.Yield();
            token.ThrowIfCancellationRequested();
            timer += Time.deltaTime;
        }
    }

    private bool IsValid()
    {
        return rectTransform != null && messageText != null;
    }

}
