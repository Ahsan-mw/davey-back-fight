using UnityEngine;

public class PlayerTargetingState : PlayerBaseState
{
    public PlayerTargetingState(PlayerStateMachine playerStateMachine) : base(playerStateMachine) { }

  
    public override void Enter()
    {
        playerStateMachine.inputReader.CanacelEvent += OnExit;
    }

    public override void Tick(float deltaTime)
    {
        
       

    }
    void OnExit()
    {
        playerStateMachine.SwitchState(new Player(playerStateMachine));
    }



    public override void Exit()
    {
        playerStateMachine.inputReader.CanacelEvent -= OnExit;
        playerStateMachine.targetFinder.CancelTarget();
        playerStateMachine.isometricPlayerFollowCamera.UnlockEnemy();
    }

   
   
}
