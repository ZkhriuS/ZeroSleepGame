using System.Linq;
using UnityEngine;

public class AudioManager : SingletoneMono<AudioManager> {
    public AudioConfigs configs;
    public ObjectPool pool;

    public void Play(AudioType type, Vector3 p) {
        var audioGo = pool.Get();
        audioGo.transform.position = p;
        audioGo.GetComponent<AudioSource>().clip = configs.configs.First(x => x.Type == type).Clip;
        Audio audio = audioGo.GetComponent<Audio>();
        audio.Bind(pool);
        audio.Play();
    }
}
