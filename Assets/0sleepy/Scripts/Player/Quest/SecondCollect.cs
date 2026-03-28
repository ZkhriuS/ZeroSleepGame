public class SecondCollect : QuestBase {
    public SecondCollect(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override void Check() {
        if (PlayerResources.Instance.Stone >= 5) {
            playerQuestSystem.NextQuest();
        }
    }

    public override void Complete() {
    }
}
