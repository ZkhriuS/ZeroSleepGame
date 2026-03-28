using System;
using System.Linq;
using UnityEngine;

public class PlayerBuilder : SingletoneMono<PlayerBuilder> {
    public PlayerBuildConfigs buildConfigs;
    public event Action<PlayerBuildType> OnBuilding;

    public void Create(PlayerBuildType type, Vector3 p, Vector3 forward) {
        var config = buildConfigs.configs.First(x => x.type == type);
        var go = GameObject.Instantiate(config.prefab);
        go.transform.position = p;
        go.transform.forward = forward;
        AudioManager.Instance.Play(AudioType.Build, p);
        OnBuilding?.Invoke(type);
    }
}
