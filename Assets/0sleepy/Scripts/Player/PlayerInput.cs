using UnityEngine;

public class PlayerInput : MonoBehaviour {
    public Joystick joystick;
    public Rigidbody rb;
    public float moveSpeed = 5;
    public float moveAcceleration = 5;
    public float rotateSpeed = 5;

    private void FixedUpdate() {
        var movement = new Vector3(joystick.Horizontal, 0, joystick.Vertical);
        var moveVelocity = movement * moveSpeed;
        moveVelocity.y = rb.linearVelocity.y;

        rb.linearVelocity = Vector3.Lerp(
            rb.linearVelocity,
            moveVelocity,
            moveAcceleration * Time.fixedDeltaTime
        );

        if (movement != Vector3.zero) {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            Quaternion newRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotateSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(newRotation);
        }
    }
}
