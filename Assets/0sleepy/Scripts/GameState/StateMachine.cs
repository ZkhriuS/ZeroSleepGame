using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;

public class StateMachine {
    protected IStateBase current;
    protected Dictionary<Type, IStateBase> states = new();

    public void Add(IStateBase stateBase) {
        states.Add(stateBase.GetType(), stateBase);
    }

    public async UniTask Set<T>() where T : IStateBase {
        if (current != null) {
            await current.Exit();
        }

        current = states[typeof(T)];
        await current.Enter();
    }

    public void SetEmpty<T>() where T : IStateBase {
        current = states[typeof(T)];
    }
}

public interface IStateBase {
    UniTask Enter();
    UniTask Exit();
}
