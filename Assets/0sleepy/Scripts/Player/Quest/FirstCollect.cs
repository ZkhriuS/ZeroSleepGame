public class FirstCollect : QuestBase {
    public FirstCollect(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override void Check() {
        if (PlayerResources.Instance.Wood >= 5) {
            playerQuestSystem.NextQuest();
        }
    }

    public override void Complete() {
    }
}
