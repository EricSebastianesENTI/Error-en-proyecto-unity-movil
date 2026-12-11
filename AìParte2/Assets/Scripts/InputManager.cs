using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

public class InputManager : MonoBehaviour
{
    private InputActions playerInputs;

    public static InputManager _INPUT_MANAGER;

    private void Awake()
    {
        if (_INPUT_MANAGER != null && _INPUT_MANAGER != this)
        {
            Destroy(this.gameObject);
            return;
        }

        _INPUT_MANAGER = this;

        playerInputs = new InputActions();

        playerInputs.Character.Touch.performed += TouchPerformed;
        playerInputs.Character.Tap.performed += TapPerformed;
        playerInputs.Character.TouchButton.performed += TouchPositionPerformed;

        playerInputs.Character.Enable();
        TouchSimulation.Enable();

        DontDestroyOnLoad(this.gameObject);
    }

    private void TouchPositionPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("TOUCH PERFORMED");
    }

    private void TapPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("TAP PERFORMED");
    }

    private void TouchPerformed(InputAction.CallbackContext context)
    {
        //Debug.Log("POSICIÓN: " + context.ReadValue<Vector2>()); //Esto falla Alex
    }

    private void Update()
    {
        InputSystem.Update();
    }    
}