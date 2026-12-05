using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("Sujeto Observado")]
    [SerializeField] private Player player;

    [Header("Elementos UI")]
    [SerializeField] private Text moneyText;
    [SerializeField] private Image inventoryIcon;
    [SerializeField] private Sprite[] inventorySprites;
    [SerializeField] private GameObject instructionsCanvas;
    [SerializeField] private GameObject stickCanvas;

    [SerializeField] private float blinkInterval = 0.25f;

    private CancellationTokenSource _blinkCT;

    private void OnEnable()
    {
        if (player == null) return;
        player.OnMoneyChanged += UpdateMoney;
        player.OnBagsChanged += UpdateInventory;
        player.OnStateChanged += UpdateState;
    }

    private void OnDisable()
    {
        if (player == null) return;
        player.OnMoneyChanged -= UpdateMoney;
        player.OnBagsChanged -= UpdateInventory;
        player.OnStateChanged -= UpdateState;
    }

    private void UpdateMoney(int dinero)
    {
        if (moneyText != null)
            moneyText.text = "$" + dinero.ToString("N0");
    }

    private void UpdateInventory(int cantidad)
    {
        if (cantidad < 3)
        {
            StopBlink();
            inventoryIcon.sprite = inventorySprites[Mathf.Clamp(cantidad, 0, 2)];
        }
        else if (_blinkCT == null)
        {
            _blinkCT = new CancellationTokenSource();
            _ = FullInventoryBlink(_blinkCT.Token);
        }
    }

    private void UpdateState(Player.Estados estado)
    {
        bool inCarreraOrDescarga = (estado == Player.Estados.EnConduccion || estado == Player.Estados.EnDescarga);
        moneyText.gameObject.SetActive(inCarreraOrDescarga);
        inventoryIcon.gameObject.SetActive(inCarreraOrDescarga);
        stickCanvas.gameObject.SetActive(inCarreraOrDescarga);

        instructionsCanvas.SetActive(estado != Player.Estados.EnConduccion);
    }

    private async Awaitable FullInventoryBlink(CancellationToken token)
    {
        bool showFirst = true;
        try
        {
            while (!token.IsCancellationRequested)
            {
                inventoryIcon.sprite = showFirst ? inventorySprites[3] : inventorySprites[4];
                showFirst = !showFirst;
                await Awaitable.WaitForSecondsAsync(blinkInterval, token);
            }
        }
        catch (System.OperationCanceledException) { }
    }

    private void StopBlink()
    {
        if (_blinkCT != null)
        {
            _blinkCT.Cancel();
            _blinkCT.Dispose();
            _blinkCT = null;
        }
    }
}