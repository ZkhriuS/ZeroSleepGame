using UnityEngine;

public class CameraController : SingletoneMono<CameraController> {
    public Transform target;
    public Vector3 offset;
    public float smoothes = 100f;

    private void LateUpdate() {
        if (target == null) {
            return;
        }

        var targetPos = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * smoothes);
    }
}
