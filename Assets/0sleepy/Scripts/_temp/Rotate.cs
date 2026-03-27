using UnityEngine;

public class Rotate : MonoBehaviour {
    public Vector3 rotate;
    private void Update() {
        transform.Rotate(rotate * Time.deltaTime * 10f);
    }
}
