using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] Canvas mainCanvas;
    [SerializeField] Canvas modeCanvas;
    [SerializeField] Canvas difficultyCanvas;
    [SerializeField] Canvas creditsCanvas;

    [SerializeField] Button exitButton;

    private void Awake()
    {
#if UNITY_ANDROID
        exitButton.gameObject.SetActive(false);
#endif
    }

    public void LoadScene(string sceneName)
    {
        SceneLoader.Instance.LoadScene(sceneName);
    }

    public void ChangeDifficulty(int difficulty)
    {
        if (difficulty < (int)DatosPartida.Difficulty.Easy || difficulty > (int)DatosPartida.Difficulty.Hard)
            difficulty = (int)DatosPartida.Difficulty.Normal;

        DatosPartida.difficulty = (DatosPartida.Difficulty)difficulty;
    }

    public void SetMultiplayer(bool isMultiplayer)
    {
        DatosPartida.isMultiplayer = isMultiplayer;
    }

    public void SetMain(bool value) {  mainCanvas.gameObject.SetActive(value); }
    public void SetMode(bool value) {  modeCanvas.gameObject.SetActive(value); }
    public void SetDifficulty(bool value) {  difficultyCanvas.gameObject.SetActive(value); }
    public void SetCredits(bool value) {  creditsCanvas.gameObject.SetActive(value); }
    public void ExitApp() { Application.Quit(); }
}
