using System;
using UnityEngine;

public class PlayerHealth : SingletoneMono<PlayerHealth> {
    public int Health = 100;
    public event Action<int> OnChangeHealth;

    public void SpendHealth(int value) {
        if (Health == 0) {
            return;
        }

        Health = Mathf.Clamp(Health -= value, 0, int.MaxValue);
        OnChangeHealth?.Invoke(Health);
    }
}
