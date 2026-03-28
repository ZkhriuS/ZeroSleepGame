using UnityEngine;

public class PlayerAnimatorBridge : SingletoneMono<PlayerAnimatorBridge> {
    public Animator animator;
    private int moveSpeedHash = Animator.StringToHash("MoveSpeed");
    private int attackHash = Animator.StringToHash("Attack");

    public void SetMoveSpeed(float speed) {
        animator.SetFloat(moveSpeedHash, speed);
    }

    public void Attack() {
        animator.SetTrigger(attackHash);
    }
}
