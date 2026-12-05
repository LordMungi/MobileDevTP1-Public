using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private Player player;

    [Header("UI Elements")]
    [SerializeField] private Text moneyText;
    [SerializeField] private Image inventoryIcon;
    [SerializeField] private Sprite[] inventorySprites;
    [SerializeField] private GameObject instructionsCanvas;
    [SerializeField] private GameObject stickCanvas;

    [SerializeField] private float blinkInterval = 0.25f;

    [Header("Bonus")]
    [SerializeField] private GameObject bonusCanvas;
    [SerializeField] private Image bonusFillbar; 
    [SerializeField] private Text bonusText;

    private CancellationTokenSource _blinkCT;

    private ControladorDeDescarga _subscribedContrDecc;

    private void OnEnable()
    {
        if (player == null) return;
        player.OnMoneyChanged += UpdateMoney;
        player.OnBagsChanged += UpdateInventory;
        player.OnStateChanged += UpdateState;
        player.OnContrDescAssigned += SuscribirContrDesc;

        if (player.ContrDesc != null)
            SuscribirContrDesc(player.ContrDesc);

        if (bonusCanvas != null)
            bonusCanvas.SetActive(false);
    }

    private void OnDisable()
    {
        if (player == null) return;
        player.OnMoneyChanged -= UpdateMoney;
        player.OnBagsChanged -= UpdateInventory;
        player.OnStateChanged -= UpdateState;
        player.OnContrDescAssigned -= SuscribirContrDesc;

        if (_subscribedContrDecc != null)
        {
            _subscribedContrDecc.OnMovingPalletChanged -= ShowBonusPanel;
            _subscribedContrDecc.OnBonusUpdate -= UpdateBonusBar;
            _subscribedContrDecc = null;
        }

        StopBlink();
    }

    private void SuscribirContrDesc(ControladorDeDescarga contr)
    {
        if (contr == null || _subscribedContrDecc == contr) return;

        if (_subscribedContrDecc != null)
        {
            _subscribedContrDecc.OnMovingPalletChanged -= ShowBonusPanel;
            _subscribedContrDecc.OnBonusUpdate -= UpdateBonusBar;
        }

        _subscribedContrDecc = contr;
        _subscribedContrDecc.OnMovingPalletChanged += ShowBonusPanel;
        _subscribedContrDecc.OnBonusUpdate += UpdateBonusBar;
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

    private void ShowBonusPanel(bool activo)
    {
        if (bonusCanvas != null)
            bonusCanvas.SetActive(activo);
    }

    private void UpdateBonusBar(float bonusActual, float bonusMaximo)
    {
        if (bonusFillbar != null && bonusMaximo > 0f)
            bonusFillbar.fillAmount = Mathf.Clamp01(bonusActual / bonusMaximo);

        if (bonusText != null)
            bonusText.text = "$" + bonusActual.ToString("0");
    }
}