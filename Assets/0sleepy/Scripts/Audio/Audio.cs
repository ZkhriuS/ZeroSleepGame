using UnityEngine;

public class Audio : MonoBehaviour {
    public AudioSource source;
    public ObjectPool pool;
    private float timer;

    public void Play() {
        source.Play();
        timer = Time.time + source.clip.length;
    }

    public void Bind(ObjectPool pool) {
        this.pool = pool;
    }

    void Update() {
        if (timer < Time.time) {
            pool.Release(gameObject);
        }
    }
}
