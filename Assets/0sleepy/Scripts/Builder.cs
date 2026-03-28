using TMPro;
using UnityEngine;

public class Builder : MonoBehaviour {
    public PlayerBuildType buildType;
    public GameObject vfx;
    public int wood = 2;
    public int stone = 5;
    public TMP_Text text;
    public bool triggered;

    void OnTriggerEnter(Collider other) {
        if (triggered) return;
        if (LayerUtils.IsLayer(other.gameObject, LayerType.Player) && Check()) {
            triggered = true;
            DoBuild();
        }
    }

    private bool Check() {
        if (PlayerResources.Instance.Wood < wood
            || PlayerResources.Instance.Stone < stone) {
            Debug.Log("не хватает ресурсов");
            return false;
        }

        PlayerResources.Instance.RemoveStone(stone);
        PlayerResources.Instance.RemoveWood(wood);
        return true;
    }

    private async void DoBuild() {
        if (buildType == PlayerBuildType.None) {
            return;
        }

        PlayerAnimatorBridge.Instance.Attack();
        //await UniTask.Delay(200, DelayType.DeltaTime);
        Level.Instance.Remove(this);
        Destroy(gameObject);
        PlayerBuilder.Instance.Create(buildType, transform.position, transform.forward);

        if (vfx) {
            var vfxGo = Instantiate(vfx);
            vfxGo.transform.position = transform.position + Vector3.up;
            Destroy(vfxGo, 2f);
        }
    }
}
