
using UnityEngine;

public class Player : PlayerBaseState
{
    private float walkingSpeed = 0.6f;
    private float runingSpeed = 1f;

    public Player(PlayerStateMachine stateMachine) : base(stateMachine)
    {

    }


    public override void Enter()
    {
        
        playerStateMachine.inputReader.TargetEvent += OnTarget;
    }

    private void OnTarget()
    {
        Debug.Log("on target function is called");
        if(playerStateMachine.targetFinder.SelectCurrentTarget())
       {
            playerStateMachine.isometricPlayerFollowCamera.FocusEnemy(playerStateMachine.targetFinder.currentTarget);
            playerStateMachine.SwitchState(new PlayerTargetingState(playerStateMachine));
        
        }
    }
    public override void Exit()
    {
        playerStateMachine.inputReader.TargetEvent-= OnTarget;
    }

    public override void Tick(float deltaTime)
    {
        Debug.Log(playerStateMachine.inputReader.MoveValue);
        Vector3 moveValue = PlayerMovementWithCamera();


        Debug.Log("Debug delta tim" + deltaTime);
        Debug.Log(playerStateMachine.moveSpeed);
        // playerStateMachine.transform.Translate(moveValue * playerStateMachine.FreeLookMoveSpeed * deltaTime);



        if (playerStateMachine.inputReader.MoveValue == Vector2.zero)
        {

            // idle antimation
            playerStateMachine.animator.SetFloat("FreeLookSpeed", 0, 0.1f, deltaTime);

            return;
        }
        bool isRuning = playerStateMachine.inputReader.isRuning;
        float currentSpeed = isRuning ? runingSpeed : walkingSpeed;


        playerStateMachine.animator.SetFloat("FreeLookSpeed", currentSpeed, 0.1f, deltaTime);



        Quaternion targetRotation = Quaternion.LookRotation(moveValue);

        //// fix the issue like player rotaion clamp on sudden move 
        ///lerp the rotaion on slow speed is rotate less  and on high move speed rotate more



        float rotationSpeed = Mathf.Lerp(
           playerStateMachine.maxRotationSpeed, playerStateMachine.minRotationSpeed, currentSpeed * Time.deltaTime
            );



        playerStateMachine.transform.rotation = Quaternion.RotateTowards(
            playerStateMachine.transform.rotation,
            targetRotation,
            rotationSpeed * deltaTime
        );
        playerStateMachine.characterController.Move(moveValue * (isRuning ? playerStateMachine.moveSpeed * 5 : playerStateMachine.moveSpeed) * deltaTime);

    }




    Vector3 PlayerMovementWithCamera()
    {

        Vector3 forward = playerStateMachine.camera.transform.forward;
        Vector3 right = playerStateMachine.camera.transform.right;
        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        return forward * playerStateMachine.inputReader.MoveValue.y + right * playerStateMachine.inputReader.MoveValue.x;

    }


}
