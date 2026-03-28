using System.Linq;

public class FirstBuild : QuestBase {
    public FirstBuild(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override void Init() {
        base.Init();
        Level.Instance.SetActiveBuilder(PlayerBuildType.Build1);
        var message = playerQuestSystem.Configs.configs.First(x => x.key == PlayerQuestType.first_build).message;
        HUDScreen.Instance.SetCurrentQuest(message);
        PlayerBuilder.Instance.OnBuilding += Building;
    }

    private void Building(PlayerBuildType type) {
        if (type == PlayerBuildType.Build1) {
            playerQuestSystem.NextQuest();
        }
    }

    public override void Check() {
    }
}
