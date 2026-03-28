using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameEntry : EntryBase {
    public GameObject playerPrefab;
    public GameObject levelPrefab;

    public override async UniTask Initialize() {
        await base.Initialize();
        var level = Instantiate(levelPrefab).GetComponent<Level>();
        var player = Instantiate(playerPrefab).GetComponent<PlayerController>();
        player.transform.position = level.PlayerInit.position;
        player.GetComponent<Rigidbody>().position = level.PlayerInit.position;
        player.transform.rotation = Quaternion.LookRotation(level.PlayerInit.forward, Vector3.up);
    }
}
