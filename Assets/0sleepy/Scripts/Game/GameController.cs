using UnityEngine;

public class GameController : SingletoneMono<GameController> {
    public GameStateType GameStateType { get; private set; } = GameStateType.Menu;

    public void SetGameStateType(GameStateType gameStateType) {
        GameStateType = gameStateType;
    }
}

public enum GameStateType {
    Menu,
    Gameplay
}
