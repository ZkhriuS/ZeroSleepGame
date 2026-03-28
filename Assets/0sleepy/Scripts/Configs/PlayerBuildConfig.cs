using System;
using UnityEngine;

[Serializable]
public class PlayerBuildConfig {
    public PlayerBuildType type;
    public GameObject prefab;
}

public enum PlayerBuildType {
    None,
    Build1,
    Build2,
    FinalBuild,
}