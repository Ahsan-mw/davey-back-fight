using UnityEngine;

public class PlayerStateMachine : StateMachine
{

    [field:SerializeField] public PlayerInputAction inputReader { get;private set; }

    private void Start()
    {
        SwitchState(new Player(this));
    }




}
