using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class PopupManager : SingletoneMono<PopupManager> {
    public Image bg;
    public List<PopupBase> popups;
    public CanvasGroup canvasGroup;
    public PopupBase current;
    public bool processing;


    public async UniTask Show<T>() where T : PopupBase {
        if (current && current.GetType() == typeof(T)) return;
        if (processing) return;

        bg.gameObject.SetActive(true);
        processing = true;
        canvasGroup.interactable = false;

        if (current != null) {
            await current.Hide();
        }

        current = popups.First(x => x.GetType() == typeof(T));
        await current.Show();

        canvasGroup.interactable = true;
        processing = false;
    }

    public async UniTask HideLast() {
        processing = true;
        canvasGroup.interactable = false;

        if (current != null) {
            await current.Hide();
            current = null;
        }

        processing = false;
        bg.gameObject.SetActive(false);
    }
}

public class PopupBase : MonoBehaviour {
    public CanvasGroup canvasGroup;
    private float duration = 0.5f;
    private void Awake() {
        canvasGroup.alpha = 0;
        gameObject.SetActive(false);
    }

    public async UniTask Show() {
        gameObject.SetActive(true);
        await canvasGroup.DOFade(1, duration);
    }

    public async UniTask Hide() {
        await canvasGroup.DOFade(0, duration);
        gameObject.SetActive(false);
    }
}
