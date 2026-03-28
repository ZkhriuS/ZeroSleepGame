using Cysharp.Threading.Tasks;
using TMPro;

public class QuestPopupContext {
    public string Mesasage;
}

public class QuestPopup : PopupBase {
    public TMP_Text messageText;

    public override UniTask Show(object ctx = null) {
        if (ctx is QuestPopupContext popupCtx) {
            messageText.text = popupCtx.Mesasage;
        }

        return base.Show(ctx);
    }

    //untiy event
    public void Close() {
        PopupManager.Instance.HideLast();
    }
}
