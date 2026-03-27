using UnityEngine;
using UnityEngine.SceneManagement;

public class InitializeGame {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnBeforeSceneLoad() {
        GameStateMachine.Initialize();
        GameStateMachine.Set<RootState>();
    }
}
