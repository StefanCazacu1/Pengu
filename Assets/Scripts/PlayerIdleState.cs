using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public override void EnterState(PlayerStateMachine player)
    {
        Debug.Log("Entered Idle State");
        player.Animator.SetFloat("Speed", 0f);
    }

    public override void ExitState(PlayerStateMachine player)
    {
        // Often nothing here for simple states
    }

    public override void UpdateState(PlayerStateMachine player)
    {
        // 1. Dash has highest priority
        if (player.InputReader.ConsumeDashPressed())
        {
            player.SwitchState(player.DashState);
            return;
        }

        // 2. Otherwise normal Idle → Move transition
        if (player.InputDirection.sqrMagnitude > 0.01f)
        {
            player.SwitchState(player.MoveState);
        }
    }

    public override void FixedUpdateState(PlayerStateMachine player)
    {
        // No movement while idle
    }
}
