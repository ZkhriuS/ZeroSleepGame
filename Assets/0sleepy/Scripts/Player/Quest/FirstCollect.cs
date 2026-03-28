using System.Linq;

public class FirstCollect : QuestBase {
    public FirstCollect(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override void Init() {
        base.Init();
        var message = playerQuestSystem.Configs.configs.First(x => x.key == PlayerQuestType.first_collect).message;
        HUDScreen.Instance.SetCurrentQuest(message);
    }
    public override void Check() {
        if (PlayerResources.Instance.Wood >= 5) {
            playerQuestSystem.NextQuest();
        }
    }

    public override void Complete() {
    }
}
