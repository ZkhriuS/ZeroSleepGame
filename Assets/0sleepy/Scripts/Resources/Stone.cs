public class Stone : CollectableBase {
    public override void Collect(CollectableBase c) {
        base.Collect(c);
        PlayerResources.Instance.AddStone(5);
        PlayerQuestSystem.Instance.CheckCurrent();
    }
}