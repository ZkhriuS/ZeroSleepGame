using UnityEngine;

public class PlayerController : MonoBehaviour {
    private void Awake() {
        CameraController.Instance.SetTarget(transform);
    }
}
