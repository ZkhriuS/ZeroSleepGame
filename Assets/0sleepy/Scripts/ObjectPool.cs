using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour {
    public GameObject prefab;
    public List<GameObject> list;
    public int prewarm = 10;

    void Awake() {
        for (int i = 0; i < prewarm; i++) {
            var newGo = GameObject.Instantiate(prefab, transform);
            list.Add(newGo);
            newGo.SetActive(false);
        }
    }

    public GameObject Get() {
        if (list.Count > 0) {
            var index = list.Count - 1;
            GameObject go = list[index];
            list.RemoveAt(index);
            go.SetActive(true);
            return go;
        }

        var newGo = GameObject.Instantiate(prefab, transform);
        return newGo;
    }

    public void Release(GameObject go) {
        list.Add(go);
        go.SetActive(true);
    }
}
