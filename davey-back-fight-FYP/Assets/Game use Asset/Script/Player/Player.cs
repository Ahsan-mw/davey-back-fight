
using UnityEngine;

public class Player : PlayerBaseState
{
    public Player(PlayerStateMachine playerStateMachine) : base(playerStateMachine)
    {
    }

    public override void Enter()
    {
    }

    public override void Exit()
    {
    }

    public override void Tick(float deltaTime)
    {
        Vector3 movement = MovementAmount();

        playerStateMachine.characterController.Move(
            movement * playerStateMachine.moveSpeed * deltaTime
        );
    }

    private Vector3 MovementAmount()
    {
        Vector3 forward = playerStateMachine.camera.transform.forward;
        Vector3 right = playerStateMachine.camera.transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector2 input = playerStateMachine.inputReader.MoveValue;

        Vector3 move =
            input.y * forward +
            input.x * right;

        return move;
    }
}
