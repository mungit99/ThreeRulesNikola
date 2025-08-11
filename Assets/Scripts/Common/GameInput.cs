using UnityEngine;
using System;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    private PlayerControls playerControls;
    public event EventHandler OnInteractPerformed;
    public event EventHandler OnShootPerformed;
    public event EventHandler OnPausePerformed;

    private void Awake()
    {
        Instance = this;
        playerControls = new PlayerControls();
        playerControls.Player.Enable();
        playerControls.Player.Interact.performed += Interact_Performed;
        playerControls.Player.Shoot.performed += Shoot_Performed;
        playerControls.Player.Pause.performed += Pause_Performed;
    }

    private void Interact_Performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractPerformed?.Invoke(obj, EventArgs.Empty);
    }

    private void Shoot_Performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnShootPerformed?.Invoke(obj, EventArgs.Empty);
    }

    private void Pause_Performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPausePerformed?.Invoke(obj, EventArgs.Empty);
    }

    private void OnDestroy()
    {
        playerControls.Player.Interact.performed -= Interact_Performed;
        playerControls.Player.Shoot.performed -= Shoot_Performed;
        playerControls.Player.Pause.performed -= Pause_Performed;
        playerControls.Dispose();
    }

    public Vector2 GetVectorNormalized()
    {
        // Returns the player's movement vector, normalized
        Vector2 inputVector = playerControls.Player.Move.ReadValue<Vector2>();
        inputVector = inputVector.normalized;
        return inputVector;
    }

    public Vector2 GetMousePosition()
    {
        Vector2 screenPosition = playerControls.Player.MousePosition.ReadValue<Vector2>();
        return Camera.main.ScreenToWorldPoint(screenPosition);
    }
}
