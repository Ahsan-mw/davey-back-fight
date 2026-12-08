using UnityEngine;

public class PlayerStateMachine : StateMachine
{
    [Header("Refrence")]
    //[field:SerializeField] Pu
    [field:SerializeField] public float moveSpeed; 
    [field:SerializeField] public PlayerInputAction inputReader { get;private set; }

    [field:SerializeField] public CharacterController characterController { get; private set; }
    [field:SerializeField] public Animator animator { get; private set; }
    [field: SerializeField] public Transform playerTransform;
    [field:SerializeField] public float turnSpeed {  get; private set; }
    [field: SerializeField]  public float minRotationSpeed = 180f;
    [field: SerializeField]  public float maxRotationSpeed = 720f;

    [field:SerializeField] public TargetFinder targetFinder { get; private set; }
    [field:SerializeField] public CameraTargetControl isometricPlayerFollowCamera { get; private set; }
    public Transform camera { get; private set; }
    private void Start()
    {
        camera = Camera.main.transform;
        SwitchState(new Player(this));
    }




}
