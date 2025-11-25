using UnityEngine;

public class PlayerMoveState : PlayerBaseState
{
    public override void EnterState(PlayerStateMachine player)
    {
        Debug.Log("Entered Move State");
        player.Animator.SetFloat("Speed", 1f);
    }

    public override void ExitState(PlayerStateMachine player)
    {
    }

    public override void UpdateState(PlayerStateMachine player)
    {
        // 1. Dash if pressed
        if (player.InputReader.ConsumeDashPressed())
        {
            player.SwitchState(player.DashState);
            return;
        }

        // 2. If no input, go back to Idle
        if (player.InputDirection.sqrMagnitude < 0.01f)
        {
            player.SwitchState(player.IdleState);
            return;
        }

        // 3. Flip sprite horizontally
        Vector2 move = player.InputReader.MoveInput;
        player.FaceHorizontal(move.x);
    }


    public override void FixedUpdateState(PlayerStateMachine player)
    {
        // Do the actual movement
        player.Move(player.InputDirection);
    }
}
