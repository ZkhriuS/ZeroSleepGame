using Cysharp.Threading.Tasks;

public class GameplayState : IStateBase {
    public async UniTask Enter() {
        await SceneLoader.SwitchSceneAsync(SceneLoader.Gameplay);
        await Curtain.Instance.Hide();
    }

    public async UniTask Exit() {
    }
}
