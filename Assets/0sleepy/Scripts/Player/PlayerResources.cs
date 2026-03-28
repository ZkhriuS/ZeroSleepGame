using UnityEngine;

public class PlayerResources : SingletoneMono<PlayerResources> {
    public int Wood;
    public int Stone;

    private HUDScreen hudScreen;

    void Awake() {
        hudScreen = HUDScreen.Instance;
        hudScreen.SetWood(Wood);
        hudScreen.SetStone(Stone);
    }

    public void AddWood(int value) {
        Wood += value;
        hudScreen.SetWood(Wood);
    }

    public void RemoveWood(int value) {
        Wood -= value;
        hudScreen.SetWood(Wood);
    }

    public void AddStone(int value) {
        Stone += value;
        hudScreen.SetStone(Stone);
    }

    public void RemoveStone(int value) {
        Stone -= value;
        hudScreen.SetStone(Stone);
    }
}
