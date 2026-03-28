using System.Collections.Generic;
using UnityEngine;

public class PlayerQuestSystem : SingletoneMono<PlayerQuestSystem> {
    public int CurrentIndex;
    public IQuestBase CurrentQuest { get; private set; }

    private List<IQuestBase> quests = new();

    private void Awake() {
        quests.Add(new FirstCollect(this));
        quests.Add(new FirstBuild(this));
        quests.Add(new SecondCollect(this));
        quests.Add(new SecondBuild(this));
        SetCurrent(quests[CurrentIndex]);
    }

    public void NextQuest() {
        CurrentIndex++;
        if (CurrentIndex <= quests.Count - 1) {
            SetCurrent(quests[CurrentIndex]);
        }
    }

    private void SetCurrent(IQuestBase questBase) {
        CurrentQuest = questBase;
        CurrentQuest.Init();
        CurrentQuest.Check();
    }

    public void CheckCurrent() {
        if (CurrentQuest == null) {
            Debug.LogError("CheckCurrent CurrentQuest == null");
            return;
        }

        CurrentQuest.Check();
    }
}

public interface IQuestBase {
    public PlayerQuestType Type { get; }
    void Init();
    void Check();
    void Complete();
}

public abstract class QuestBase : IQuestBase {
    protected PlayerQuestSystem playerQuestSystem;
    public abstract PlayerQuestType Type { get; }

    public QuestBase(PlayerQuestSystem playerQuestSystem) {
        this.playerQuestSystem = playerQuestSystem;
    }

    public virtual void Init() {
    }

    public abstract void Check();

    public virtual void Complete() {
    }
}

public class FirstCollect : QuestBase {
    public FirstCollect(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override PlayerQuestType Type => PlayerQuestType.first_collect;

    public override void Check() {
        if (PlayerResources.Instance.Wood >= 5) {
            playerQuestSystem.NextQuest();
        }
    }

    public override void Complete() {
    }
}

public class SecondCollect : QuestBase {
    public SecondCollect(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override PlayerQuestType Type => PlayerQuestType.first_collect;

    public override void Check() {
        if (PlayerResources.Instance.Stone >= 5) {
            playerQuestSystem.NextQuest();
        }
    }

    public override void Complete() {
    }
}

public class FirstBuild : QuestBase {
    public FirstBuild(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override PlayerQuestType Type => PlayerQuestType.first_build;

    public override void Init() {
        base.Init();
        Level.Instance.SetActiveBuilder(PlayerBuildType.Build1);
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

public class SecondBuild : QuestBase {
    public SecondBuild(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override PlayerQuestType Type => PlayerQuestType.first_build;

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