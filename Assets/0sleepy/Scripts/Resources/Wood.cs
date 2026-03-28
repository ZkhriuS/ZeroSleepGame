public class Wood : CollectableBase {
    public override void Collect(CollectableBase c) {
        base.Collect(c);
        PlayerResources.Instance.AddWood(5);
        PlayerQuestSystem.Instance.CheckCurrent();
    }
}
