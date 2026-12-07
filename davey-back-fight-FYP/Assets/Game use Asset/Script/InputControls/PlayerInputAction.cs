using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputAction : MonoBehaviour
{

    private Control control;


    public Vector2 MoveValue { get; private set; }

    public bool isRuning {  get; private set; }

    private void Awake()
    {
        control = new Control(); 
    }


    private void OnEnable()
    {

        control.Player.Enable();
        control.Player.Move.performed += OnMove;
        control.Player.Move.canceled += OnMove;
        control.Player.Sprint.performed += OnSprint;
        control.Player.Sprint.canceled += OnSprint;




    }


    private void OnDisable()
    {
        
        control.Player.Move.canceled -= OnMove;
        MoveValue = Vector2.zero;
        control.Player.Sprint.performed -= OnSprint;
        control.Player.Sprint.canceled-= OnSprint;

        control.Player.Disable();

    }

    private void OnMove(InputAction.CallbackContext context)

    {

        MoveValue = context.ReadValue<Vector2>();

    }

    private void OnSprint(InputAction.CallbackContext context)
    {
        isRuning = context.ReadValueAsButton();
    }




}
