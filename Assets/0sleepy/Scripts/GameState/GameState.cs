using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameState : IStateBase {
    public async UniTask Enter() {
        await SceneLoader.SwitchSceneAsync(SceneLoader.Game);
        await UniTask.Yield();
        GameEntry entry = GameObject.FindFirstObjectByType<GameEntry>();
        await entry.Initialize();
        await Curtain.Instance.Hide();
        Curtain.Instance.HideRoot();
        entry.Setup();
    }

    public async UniTask Exit() {
        await Curtain.Instance.Show();
    }
}
