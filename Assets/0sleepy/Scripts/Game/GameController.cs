using UnityEngine;

public class GameController : SingletoneMono<GameController> {
    public void Setup() {
        PlayerHealth.Instance.OnChangeHealth += PlayerHealthChange;
    }

    void OnDestroy() {
        if (PlayerHealth.Instance) {
            PlayerHealth.Instance.OnChangeHealth -= PlayerHealthChange;
        }
    }

    private void PlayerHealthChange(int health) {
        if (health == 0) {
            LoseGame();
        }
    }

    private void LoseGame() {
        Debug.Log("Lose Game");
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.B)) {
            PopupManager.Instance.Show<WinPopup>();
        }

        if (Input.GetKeyDown(KeyCode.N)) {
            PopupManager.Instance.HideLast();
        }
    }
}


