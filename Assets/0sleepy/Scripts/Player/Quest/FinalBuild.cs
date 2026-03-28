using System.Linq;

public class FinalBuild : QuestBase {
    public FinalBuild(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override void Init() {
        base.Init();
        var message = playerQuestSystem.Configs.configs.First(x => x.key == PlayerQuestType.final_build).message;
        HUDScreen.Instance.SetCurrentQuest(message);
        Level.Instance.SetActiveBuilder(PlayerBuildType.FinalBuild);
        PlayerBuilder.Instance.OnBuilding += Building;
    }

    private void Building(PlayerBuildType type) {
        if (type == PlayerBuildType.FinalBuild) {
            playerQuestSystem.NextQuest();
            PopupManager.Instance.Show<WinPopup>();
        }
    }

    public override void Check() {
    }
}