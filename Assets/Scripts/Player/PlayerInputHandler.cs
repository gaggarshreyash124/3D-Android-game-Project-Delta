using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    PlayerActionControls inputActions;

    public Vector2 MoveInput {get; private set;}
    public bool JumpInput;
    public bool PauseInput;
    public Vector2 SetTarget {get; private set;}

    void Awake()
    {
        inputActions = new PlayerActionControls();
    }
    void OnEnable()
    {
        inputActions.Enable();
    }
    void OnDisable()
    {
        inputActions.Disable();
    }
    void Update()
    {
        inputActions.Player.Move.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += ctx => MoveInput = Vector2.zero;
        
        inputActions.Player.Jump.performed += ctx => JumpInput = true;
        inputActions.Player.Jump.canceled += ctx => JumpInput = false;

        inputActions.Player.Pause.performed += ctx => PauseInput = true;
        inputActions.Player.Pause.canceled += ctx => PauseInput = false;

        inputActions.Player.SetTarget.performed += ctx => SetTarget = ctx.ReadValue<Vector2>();
        inputActions.Player.SetTarget.canceled += ctx => SetTarget = Vector2.zero;
    }
}
