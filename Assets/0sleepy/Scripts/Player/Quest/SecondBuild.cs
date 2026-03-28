public class SecondBuild : QuestBase {
    public SecondBuild(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override void Init() {
        base.Init();
        Level.Instance.SetActiveBuilder(PlayerBuildType.Build2);
        PlayerBuilder.Instance.OnBuilding += Building;
    }

    private void Building(PlayerBuildType type) {
        if (type == PlayerBuildType.Build2) {
            playerQuestSystem.NextQuest();
        }
    }

    public override void Check() {
    }
}