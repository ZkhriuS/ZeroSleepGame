using UnityEngine;

public class SingletoneMono<T> : MonoBehaviour where T : Component {
    private static T instance;
    public static T Instance {
        get {
            if (instance == null) {
                instance = FindFirstObjectByType<T>();
            }

            return instance;
        }
    }
}

