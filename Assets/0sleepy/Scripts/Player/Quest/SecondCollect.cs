using System.Linq;

public class SecondCollect : QuestBase {
    public SecondCollect(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override void Init() {
        base.Init();
        var message = playerQuestSystem.Configs.configs.First(x => x.key == PlayerQuestType.second_collect).message;
        HUDScreen.Instance.SetCurrentQuest(message);
    }

    public override void Check() {
        if (PlayerResources.Instance.Stone >= 5) {
            playerQuestSystem.NextQuest();
        }
    }

    public override void Complete() {
    }
}
