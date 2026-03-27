using Cysharp.Threading.Tasks;
public class GameState : SingletoneMono<GameState> {
    private StateMachine stateMachine;
    private bool inited;

    private void Awake() {
        DontDestroyOnLoad(gameObject);

    }

    public async UniTask Set<T>() where T : IStateBase {
        TryInit();
        await stateMachine.Set<T>();
    }

    public void SetEmptyRoot() {
        TryInit();
        stateMachine.SetEmpty<RootState>();
    }

    private void TryInit() {
        if (!inited) {
            inited = true;
            stateMachine = new();
            stateMachine.Add(new RootState());
            stateMachine.Add(new GameplayState());
        }
    }
}

public class RootState : IStateBase {
    public async UniTask Enter() {
        await SceneLoader.SwitchSceneAsync(SceneLoader.Root);
        await Init();
        await GameState.Instance.Set<GameplayState>();
    }

    private async UniTask Init() {
        await UniTask.Delay(1000);
    }

    public async UniTask Exit() {
    }
}

public class MenuState : IStateBase {
    public async UniTask Enter() {
        await SceneLoader.SwitchSceneAsync(SceneLoader.Gameplay);
    }

    public async UniTask Exit() {
    }
}

public class GameplayState : IStateBase {
    public async UniTask Enter() {
    }

    public async UniTask Exit() {
    }
}