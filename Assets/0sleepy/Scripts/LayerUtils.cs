using UnityEngine;

public static class LayerUtils {
    public static bool IsInLayerMask(int layer, LayerType layerMask) {
        return (layerMask & (LayerType)(1 << layer)) != 0;
    }

    public static bool IsLayer(GameObject obj, LayerType layerMask) {
        return IsInLayerMask(obj.layer, layerMask);
    }
}

public enum LayerType {
    Player = 1 << 10
}