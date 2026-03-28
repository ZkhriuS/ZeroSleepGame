using UnityEngine;

public class CollectableBase : MonoBehaviour {
    private bool collected = false;
    void OnCollisionEnter(Collision collisionInfo) {
        if (collected) return;
        if (LayerUtils.IsLayer(collisionInfo.gameObject, LayerType.Player)) {
            collected = true;
            Debug.Log($"{nameof(CollectableBase)}  {name}");
            Collect(this);
            PlayerAnimatorBridge.Instance.Attack();
            Destroy(gameObject);
        }
    }

    public virtual void Collect(CollectableBase c) {
        AudioManager.Instance.Play(AudioType.Collect, transform.position);
    }
}