using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RootState : IStateBase {
    public async UniTask Enter() {
        if (SceneManager.GetActiveScene().name != SceneLoader.Root) {
            await SceneLoader.SwitchSceneAsync(SceneLoader.Root);
        }

        await UniTask.Yield();
        RootEntry entry = GameObject.FindFirstObjectByType<RootEntry>();
        await entry.Initialize();
        await GameStateMachine.Set<GameplayState>();
    }

    private async UniTask Init() {
        await UniTask.Delay(1000);
    }

    public async UniTask Exit() {
    }
}