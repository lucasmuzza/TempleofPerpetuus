using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 movementInput;
    public bool isInteracting;
    public bool isJumping;
    public bool hasRestarted;

    public UnityEvent onInteract;
    public UnityEvent onPause;
    public UnityEvent onRestartLevel;
    

    public void OnMove(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            movementInput = context.ReadValue<Vector2>();

        }
        else if(context.canceled)
        {
            Debug.Log("Stopping");
            movementInput = Vector2.zero;          
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            Debug.Log("Interacting");
            isInteracting = true;
            onInteract?.Invoke();
        }
        else{
            isInteracting = false;
        }
    }
    public void OnJumping(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            Debug.Log("Jumping");
            isJumping = true;
        }
        else
        {
            isJumping = false;
        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            Debug.Log("Pausing");
            onPause?.Invoke();
        }
    }
    public void OnRestart(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            hasRestarted = true;
            onRestartLevel?.Invoke();
        }
        else{
            hasRestarted = false;
        }
    }

    public bool DidInteract()
    {
        return isInteracting;
    }

    public bool DidJump()
    {
        return isJumping;
    }
    public bool DidRestart()
    {
        return hasRestarted; 
    }
}
