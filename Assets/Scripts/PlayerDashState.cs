using UnityEngine;

public class PlayerDashState : PlayerBaseState
{
    private float dashTimeRemaining;
    private Vector3 dashDirection;

    public override void EnterState(PlayerStateMachine player)
    {
        // Decide dash direction:
        // If there is input right now, use it; otherwise use last move dir.
        if (player.InputDirection.sqrMagnitude > 0.001f)
            dashDirection = player.InputDirection.normalized;
        else if (player.LastMoveDirection.sqrMagnitude > 0.001f)
            dashDirection = player.LastMoveDirection.normalized;
        else
            dashDirection = player.transform.forward; // fallback

        dashTimeRemaining = player.dashDuration;

        // Optional: play dash animation
        if (player.Animator != null)
        {
            player.Animator.SetTrigger("Dash");   // if you have a trigger
        }
    }

    public override void ExitState(PlayerStateMachine player)
    {
        // Optional: reset things when dash ends
    }

    public override void UpdateState(PlayerStateMachine player)
    {
        dashTimeRemaining -= Time.deltaTime;

        if (dashTimeRemaining <= 0f)
        {
            // Decide what to go back to: Move if still moving, else Idle
            if (player.InputDirection.sqrMagnitude > 0.01f)
                player.SwitchState(player.MoveState);
            else
                player.SwitchState(player.IdleState);
        }
    }

    public override void FixedUpdateState(PlayerStateMachine player)
    {
        // Move in dashDirection at dashSpeed, ignoring normal InputDirection
        Vector3 velocity = dashDirection * player.dashSpeed;
        Vector3 newPos = player.Rb.position + velocity * Time.fixedDeltaTime;
        newPos.y = player.Rb.position.y;

        player.Rb.MovePosition(newPos);
    }
}
