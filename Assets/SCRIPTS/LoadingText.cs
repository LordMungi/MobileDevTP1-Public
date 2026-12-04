using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class LoadingText : MonoBehaviour
{
    [SerializeField] Text text;

    private int _dotCount = 0;
    void Start()
    {
        UpdateLoading();
    }

    void Update()
    {

    }

    private async void UpdateLoading()
    {
        CancellationToken ct = destroyCancellationToken;
        
        while (!ct.IsCancellationRequested)
        {
            _dotCount = (_dotCount % 3) + 1;

            string dots = "";
            for (int i = 0; i < _dotCount; i++)
                dots += ".";

            text.text = "Loading" + dots;
            await Awaitable.WaitForSecondsAsync(0.3f, ct);
        }
    }
}
