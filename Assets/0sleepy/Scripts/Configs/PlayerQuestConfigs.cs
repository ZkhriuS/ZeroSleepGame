using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerQuestConfigs", menuName = "ScriptableObjects/PlayerQuestConfigs")]
public class PlayerQuestConfigs : ScriptableObject {
    public List<PlayerQuestConfig> configs;
}

[Serializable]
public class PlayerQuestConfig {
    public PlayerQuestType key;
    public string message;
}

public enum PlayerQuestType {
    first_collect,
    first_build,
    second_collect,
    second_build,
    final_collect,
    final_build,
}