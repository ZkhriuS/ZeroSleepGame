using Cysharp.Threading.Tasks;
using UnityEngine;

public class RootEntry : EntryBase {
    public GameObject[] gameObjects;

    public override async UniTask Initialize() {
        await base.Initialize();
        await UniTask.Delay(300);
        await Curtain.Instance.SetRootSlider(0.3f);

        foreach (var go in gameObjects) {
            var newGo = GameObject.Instantiate(go);
            DontDestroyOnLoad(newGo);
        }

        await UniTask.Delay(500);
        await Curtain.Instance.SetRootSlider(0.7f);
        await UniTask.Delay(300);
        await Curtain.Instance.SetRootSlider(1f);
        await UniTask.Delay(200);
    }
}

public class EntryBase : MonoBehaviour {
    public virtual UniTask Initialize() {
        return UniTask.CompletedTask;
    }
}