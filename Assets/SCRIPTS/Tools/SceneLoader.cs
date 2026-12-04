using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private SceneLoader() { }
    private static SceneLoader _instance;

    private bool _isLoading = false;

    public static SceneLoader Instance
    {
        get
        {
            if (_instance == null)
                _instance = new GameObject("SceneLoader").AddComponent<SceneLoader>();
            return _instance;
        }
        private set { _instance = value; }
    }


    private void Awake()
    {
        DontDestroyOnLoad(this);
    }

    public async void LoadScene(string scene)
    {
        if (_isLoading) return;
        _isLoading = true;

        try
        {
            Scene activeScene = SceneManager.GetActiveScene();
            bool shouldLoad = false;

            await Load("Loading");
            await Unload(activeScene.name);
            Awaitable loadScene = Load(scene, canActivate: () => shouldLoad);
            await Awaitable.WaitForSecondsAsync(3f);
            shouldLoad = true;
            await loadScene;
            await Unload("Loading");
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async Awaitable Load(string scene, Func<bool> canActivate = null)
    {
        canActivate ??= () => true;
        CancellationToken ct = Application.exitCancellationToken;

        AsyncOperation op = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
        op.allowSceneActivation = canActivate();

        while (op.progress < 0.9f)
        {
            Debug.Log(op.progress);
            await Awaitable.NextFrameAsync(ct);
        }

        while (!canActivate())
        {
            await Awaitable.NextFrameAsync(ct);
        }
        op.allowSceneActivation = true;
        await op;
    }

    private async Awaitable Unload(string scene)
    {
        AsyncOperation op = SceneManager.UnloadSceneAsync(scene);
        if (op != null)
            await op;
    }
}
