using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Level : SingletoneMono<Level> {
    public Transform PlayerInit;
    public List<Builder> builders;

    private void Awake() {
        foreach (var b in builders) {
            b.gameObject.SetActive(false);
        }
    }

    public void SetActiveBuilder(PlayerBuildType buildType) {
        var builder = builders.First(x => x.buildType == buildType);
        builder.gameObject.SetActive (true);
    }

    public void Remove(Builder b) {
        builders.Remove(b);
    }
}
