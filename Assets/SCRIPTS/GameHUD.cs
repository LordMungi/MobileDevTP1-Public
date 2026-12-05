using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    [SerializeField] private GameObject timeCanvas;
    [SerializeField] private Text globalTime;

    [SerializeField] private GameObject panelPlayer1;
    [SerializeField] private GameObject panelPlayer2;

    private void Awake()
    {
        timeCanvas.SetActive(false);
    }

    private void Start()
    {        
        if (panelPlayer2 != null)
            panelPlayer2.SetActive(DatosPartida.isMultiplayer);

        if (GameManager.Instancia != null)
            GameManager.Instancia.OnTimeChanged += UpdateTime;
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.OnTimeChanged -= UpdateTime;
    }

    private void UpdateTime(float timeLeft)
    {
        if (!timeCanvas.activeSelf)
            timeCanvas.SetActive(true);

        if (globalTime == null) return;
        int minutos = Mathf.FloorToInt(timeLeft / 60f);
        int segundos = Mathf.FloorToInt(timeLeft % 60f);
        globalTime.text = $"{minutos:00}:{segundos:00}";
    }
}