using UnityEngine;

public abstract  class StateMachine : MonoBehaviour

{

    private State currentState;


    private void Start()
    {
        currentState?.Enter();
    }

  public  void SwitchState(State newState)
    {
        currentState?.Exit();
        currentState = newState; 
        newState?.Enter();

    }


    private void Update()
    {
        currentState?.Tick( Time.deltaTime);
    }

}
