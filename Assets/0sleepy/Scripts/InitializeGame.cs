using UnityEngine;

public class InitializeGame {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void OnBeforeSceneLoad() {
        Init();
        GameStateMachine.Initialize();
        GameStateMachine.Set<RootState>();
    }

    private static void Init() {
        GameObject curtainLoaded = Resources.Load("Curtain") as GameObject;
        GameObject curtainGo = GameObject.Instantiate(curtainLoaded);
        GameObject.DontDestroyOnLoad(curtainGo);
        Curtain curtain = curtainGo.GetComponent<Curtain>();
        curtain.ShowRoot();
    }
}
