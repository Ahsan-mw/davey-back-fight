using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputAction : MonoBehaviour
{

    private Control control;


    public Vector2 moveValue; 
    private void Awake()
    {
        control = new Control(); 
    }


    private void OnEnable()
    {
        control.Player.Enable();
        control.Player.Move.performed += OnMove;
        control.Player.Move.canceled += OnMove;


    }


    private void OnDisable()
    {
        control.Player.Disable();
        control.Player.Move.canceled -= OnMove;
        moveValue = Vector2.zero;
        control.Player.Disable();

    }

    private void OnMove(InputAction.CallbackContext context)

    {

        moveValue = context.ReadValue<Vector2>();

    }




}
