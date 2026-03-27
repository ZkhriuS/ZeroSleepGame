using UnityEngine;

public class PlayerInput : MonoBehaviour {
    public Joystick joystick;
    public Rigidbody rigidbody;
    public float speed = 5;

    private void Update() {
        rigidbody.linearVelocity = new Vector3(joystick.Horizontal, 0, joystick.Vertical) * speed;
    }
}
