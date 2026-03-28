using System.Collections;
using UnityEngine;

public class WinPopup : PopupBase {
    //untiy button events
    public async void PlayAgain() {
        await PopupManager.Instance.HideLast();
        GameStateMachine.Set<GameState>();
    }
}
