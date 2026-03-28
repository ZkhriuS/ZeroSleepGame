using System.Linq;
using UnityEngine;

public class PlayerBuilder : SingletoneMono<PlayerBuilder> {
    public PlayerBuildConfigs buildConfigs;

    public void Create(PlayerBuildType type, Vector3 p, Quaternion r) {
        var config = buildConfigs.configs.First(x => x.type == type);
        var go = GameObject.Instantiate(config.prefab);
        go.transform.position = p;
        go.transform.rotation = r;
        AudioManager.Instance.Play(AudioType.Build, p);
    }
}
