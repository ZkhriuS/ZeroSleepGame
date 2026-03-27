using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class ScreenManager : SingletoneMono<ScreenManager> {
    public CanvasGroup canvasGroup;
    public List<ScreenBase> screens;
    public ScreenBase currrent;

    void Awake() {
        foreach (var screen in screens) {
            screen.Initialize();
        }
    }

    public async UniTask Set<T>() where T : ScreenBase {
        canvasGroup.interactable = false;

        if (currrent) {
            await currrent.Hide();
        }

        var found = screens.First(x => x is T);
        currrent = found;
        await currrent.Show();
        canvasGroup.interactable = true;
    }
}

public class ScreenBase : MonoBehaviour {
    public CanvasGroup canvasGroup;

    public virtual void Initialize() {
        canvasGroup.alpha = 0;
    }

    public virtual async UniTask Show() {
        await canvasGroup.DOFade(1f, 0.5f);
    }

    public virtual async UniTask Hide() {
        await canvasGroup.DOFade(0f, 0.5f);
    }
}