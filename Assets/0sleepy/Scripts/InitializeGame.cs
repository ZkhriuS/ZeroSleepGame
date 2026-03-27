using UnityEngine;
using UnityEngine.SceneManagement;

public class InitializeGame {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnBeforeSceneLoad() {
        return;
        var active = SceneManager.GetActiveScene();
        GameObject curtainGo = Resources.Load("Curtain") as GameObject;
        GameObject gameStateGo = Resources.Load("GameState") as GameObject;
        GameObject.Instantiate(gameStateGo);
        GameObject.Instantiate(curtainGo);
        GameState gameState = gameStateGo.GetComponent<GameState>();

        //if (active.name == SceneLoader.Root) {
        //    gameState.SetEmptyRoot();
        //    return;
        //}


        gameState.Set<RootState>();
    }
}
