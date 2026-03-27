using System;
using Cysharp.Threading.Tasks;

public static class GameStateMachine {
    private static StateMachine stateMachine;
    public static void Initialize() {
        stateMachine = new();
        stateMachine.Add(new RootState());
        stateMachine.Add(new GameplayState());
    }

    public static async UniTask Set<T>() where T : IStateBase {
        await stateMachine.Set<T>();
    }
}
