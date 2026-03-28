using System;
using TMPro;
using UnityEngine;

public class Builder : MonoBehaviour {
    public BuildType buildType;
    public int wood = 2;
    public int stone = 5;
    public TMP_Text text;
    public bool triggered;

    void OnTriggerEnter(Collider other) {
        if (triggered) return;
        if (LayerUtils.IsLayer(other.gameObject, LayerType.Player) && Check()) {
            triggered = true;
            Destroy(gameObject);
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

    private void DoBuild() {
        if (buildType == BuildType.None) {
            return;
        }

        PlayerBuilder.Instance.Create(buildType, transform.position, transform.rotation);
    }
}
