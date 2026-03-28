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
        quests.Add(new FinalCollect(this));
        quests.Add(new FinalBuild(this));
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
    void Init();
    void Check();
    void Complete();
}

public abstract class QuestBase : IQuestBase {
    protected PlayerQuestSystem playerQuestSystem;

    public QuestBase(PlayerQuestSystem playerQuestSystem) {
        this.playerQuestSystem = playerQuestSystem;
    }

    public virtual void Init() {
    }

    public abstract void Check();

    public virtual void Complete() {
    }
}


public class FinalCollect : QuestBase {
    public FinalCollect(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override void Check() {
        if (PlayerResources.Instance.Wood >= 5 && PlayerResources.Instance.Wood >= 5) {
            playerQuestSystem.NextQuest();
        }
    }

    public override void Complete() {
    }
}

public class FinalBuild : QuestBase {
    public FinalBuild(PlayerQuestSystem playerQuestSystem) : base(playerQuestSystem) {
    }

    public override void Init() {
        base.Init();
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