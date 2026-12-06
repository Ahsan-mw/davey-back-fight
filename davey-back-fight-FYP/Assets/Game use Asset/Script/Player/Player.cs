using UnityEngine;

public class Player : PlayerBaseState

{
    public Player(PlayerStateMachine playerStateMachine):base(playerStateMachine)
    {

    }


    public override void Enter()
    {
        throw new System.NotImplementedException();
    }

    public override void Exit()
    {
        throw new System.NotImplementedException();
    }

    public override void Tick(float deltaTime)
    {
        Debug.Log("ahasn");
        Debug.Log(playerStateMachine.inputReader.moveValue);
    }

  
}
