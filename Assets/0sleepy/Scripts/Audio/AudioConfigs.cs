using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioConfigs", menuName = "ScriptableObjects/AudioConfigs")]
public class AudioConfigs : ScriptableObject {
    public List<AudioConfig> configs;
}

[Serializable]
public class AudioConfig {
    public AudioType Type;
    public AudioClip Clip;
}

public enum AudioType {
    Collect,
    Build
}