using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Curtain : SingletoneMono<Curtain> {
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image image;
    [SerializeField] private Slider rootSlider;
    [SerializeField] private GameObject rootBox;
    [SerializeField] private float duration = 0.3f;
    private bool processing;

    private void Awake() {
        canvasGroup.alpha = 0;
        image.gameObject.SetActive(false);
    }

    public async UniTask Show() {
        if (processing) {
            return;
        }

        processing = true;
        image.gameObject.SetActive(true);
        await canvasGroup.DOFade(1, duration);
    }

    public async UniTask Hide() {
        await canvasGroup.DOFade(0, duration);
        image.gameObject.SetActive(false);
        processing = false;
    }

    public async UniTask SetRootSlider(float value) {
        await rootSlider.DOValue(value, 0.1f);
    }

    public void ShowRoot() {
        rootBox.SetActive(true);
        canvasGroup.alpha = 1;
        image.gameObject.SetActive(true);
    }

    public void HideRoot() {
        rootBox.SetActive(false);
    }
}
