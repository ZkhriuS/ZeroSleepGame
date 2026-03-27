using UnityEngine;

public class CameraController : SingletoneMono<CameraController> {
    public Transform target;
    public Vector3 offset;
    public float smoothes = 100f;

    private void Update() {
        if (target == null) return;
        Vector3 targetPos = TargetOffset();
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * smoothes);
    }

    public void SetTarget(Transform target) {
        this.target = target;
        transform.position = TargetOffset();
    }

    private Vector3 TargetOffset() => target.position + offset;
}
