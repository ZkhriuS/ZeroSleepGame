using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameEntry : EntryBase {
    public GameObject playerPrefab;
    public GameObject levelPrefab;
    public GameController controller;

    public override async UniTask Initialize() {
        await base.Initialize();
        Level level = Instantiate(levelPrefab).GetComponent<Level>();
        PlayerController player = Instantiate(playerPrefab).GetComponent<PlayerController>();
        player.transform.position = level.PlayerInit.position;
        player.GetComponent<Rigidbody>().position = level.PlayerInit.position;
        player.transform.rotation = Quaternion.LookRotation(level.PlayerInit.forward, Vector3.up);
    }

    public void Setup() {
        controller.Setup();
    }
}
