using UnityEngine;

public class PlayerStateMachine : StateMachine
{
    [Header("Refrence")]
    //[field:SerializeField] Pu
    [field:SerializeField] public float moveSpeed; 
    [field:SerializeField] public PlayerInputAction inputReader { get;private set; }

    [field:SerializeField] public CharacterController characterController { get; private set; }
     public Transform camera { get; private set; }
    private void Start()
    {
        camera = Camera.main.transform;
        SwitchState(new Player(this));
    }




}
