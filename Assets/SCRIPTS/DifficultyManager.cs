using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    [SerializeField] private GameObject obstacles;
    [SerializeField] private GameObject taxis;
    [SerializeField] private BolsaManager bolsaManager;

    private bool _obstaclesApplied = false;
    
    private void Awake()
    {

    }

    private void Start()
    {
        if (bolsaManager != null)
        {
            switch (DatosPartida.difficulty)
            {
                case DatosPartida.Difficulty.Normal:
                    bolsaManager.FilterByDifficulty(0.75f);
                    break;
                case DatosPartida.Difficulty.Hard:
                    bolsaManager.FilterByDifficulty(0.5f);
                    break;
            }
        }
    }

    private void Update()
    {
        if (!_obstaclesApplied && GameManager.Instancia != null && GameManager.Instancia.EstAct == GameManager.EstadoJuego.Jugando)
        {
            switch (DatosPartida.difficulty)
            {
                case DatosPartida.Difficulty.Easy:
                    obstacles.gameObject.SetActive(false);
                    break;
                case DatosPartida.Difficulty.Normal:
                    taxis.gameObject.SetActive(false);
                    break;
            }
            _obstaclesApplied = true;
        }
    }
}