using UnityEngine;

public class PlayerDieState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager player)
    {
        player.SetDebugState(PlayerStateEnum.Die);
        
        player.isDead = true;
        player.animator.SetBool("Die", true);
        
        player.GetComponent<CharacterController>().enabled = false;
        
        player.stats.PlayerDie();
    }

    public override void UpdateState(PlayerStateManager player) {}

    public override void ExitState(PlayerStateManager player) {}
}