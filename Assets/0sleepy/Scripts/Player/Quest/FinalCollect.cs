using System.Linq;

public class FinalCollect : QuestBase {
    public FinalCollect(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override void Init() {
        base.Init();
        var message = playerQuestSystem.Configs.configs.First(x => x.key == PlayerQuestType.final_collect).message;
        HUDScreen.Instance.SetCurrentQuest(message);
    }

    public override void Check() {
        if (PlayerResources.Instance.Wood >= 5 && PlayerResources.Instance.Stone >= 5) {
            playerQuestSystem.NextQuest();
        }
    }

    public override void Complete() {
    }
}
