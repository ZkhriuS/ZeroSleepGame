using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader {
    public static string Root = "Root";
    public static string Gameplay = "Gameplay";

    public static async UniTask SwitchSceneAsync(string newScene) {
        Scene currentScene = SceneManager.GetActiveScene();
        await SceneManager.LoadSceneAsync(newScene, LoadSceneMode.Additive);
        Scene loadedScene = SceneManager.GetSceneByName(newScene);
        SceneManager.SetActiveScene(loadedScene);
        await SceneManager.UnloadSceneAsync(currentScene);
    }
}
