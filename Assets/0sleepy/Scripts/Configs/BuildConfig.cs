using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BuildConfig", menuName = "ScriptableObjects/BuildConfigs", order = 1)]
public class BuildConfigs : ScriptableObject {
    public List<BuildConfig> configs;
}

[Serializable]
public class BuildConfig {
    public BuildType type;
    public GameObject prefab;
}

public enum BuildType {
    None,
    Test1
}