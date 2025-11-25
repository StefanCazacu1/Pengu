using UnityEngine;
using UnityEngine.InputSystem;   // Important!
    
public class PlayerInputReader : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    // Exposed to the rest of your code
    public Vector2 MoveInput { get; private set; }
    public bool AttackPressed { get; private set; }
    public bool DashPressedThisFrame { get; private set; }

    private InputSystem_Actions controls;

    private void Awake()
    {
        controls = new InputSystem_Actions();
        // Hook this script up to the "Player" action map callbacks
        controls.Player.SetCallbacks(this);
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    /* =========  CALLBACKS FROM INPUT SYSTEM  ========= */

    // Move is a Value/Vector2 action
    public void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    // Attack is a Button action
    public void OnAttack(InputAction.CallbackContext context)
    {
        // Only react when the button is actually pressed
        if (context.performed)
            AttackPressed = true;
        if (context.canceled)
            AttackPressed = false;
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        // Only care about the moment it’s pressed
        if (context.performed)
        {
            DashPressedThisFrame = true;
        }
    }

    public bool ConsumeDashPressed()
    {
        bool pressed = DashPressedThisFrame;
        DashPressedThisFrame = false;
        return pressed;
    }

    // You have these in your asset too; you can fill them in later
    public void OnLook(InputAction.CallbackContext context) { }
    public void OnInteract(InputAction.CallbackContext context) { }
    public void OnCrouch(InputAction.CallbackContext context) { }
    public void OnJump(InputAction.CallbackContext context) { }
    public void OnPrevious(InputAction.CallbackContext context) { }
    public void OnNext(InputAction.CallbackContext context) { }

}
