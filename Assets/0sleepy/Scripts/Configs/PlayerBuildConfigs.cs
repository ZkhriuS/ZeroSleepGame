using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerBuildConfigs", menuName = "ScriptableObjects/PlayerBuildConfigs")]
public class PlayerBuildConfigs : ScriptableObject {
    public List<PlayerBuildConfig> configs;
}

