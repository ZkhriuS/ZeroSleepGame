using TMPro;

public class HUDScreen : SingletoneMono<HUDScreen> {
    public TMP_Text woodText;
    public TMP_Text stoneText;

    public void TestClick() {
        GameStateMachine.Set<GameState>();
    }

    public void SetWood(int wood) {
        woodText.SetText("{0}", wood);
    }

    public void SetStone(int stone) {
        stoneText.SetText("{0}", stone);
    }

    public void SetCurrentQuest() {

    }
}
