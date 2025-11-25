using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerStateMachine : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    public Transform SpriteRoot; 

    [HideInInspector] public Rigidbody Rb;

    // This comes from your new Input System reader
    public PlayerInputReader InputReader;

    // Direction on XZ plane that all states will use
    public Vector3 InputDirection { get; private set; }

    // All the states this machine can be in
    [HideInInspector] public PlayerBaseState currentState;
    [HideInInspector] public PlayerIdleState IdleState = new PlayerIdleState();
    [HideInInspector] public PlayerMoveState MoveState = new PlayerMoveState();

    [Header("Dash")]
    public float dashSpeed = 12f;
    public float dashDuration = 0.2f;

    [HideInInspector] public Vector3 LastMoveDirection { get; private set; }

    [HideInInspector] public PlayerDashState DashState = new PlayerDashState();

    public Animator Animator;

    private void Awake()
    {
        Rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        // Starting state
        SwitchState(IdleState);
    }

    private void Update()
    {
        // 1. Read inputs and store them in a simple form
        ReadInput();

        // 2. Let current state react to that input
        currentState?.UpdateState(this);
    }

    private void FixedUpdate()
    {
        // Let current state do physics stuff
        currentState?.FixedUpdateState(this);
    }

    private void ReadInput()
    {
        if (InputReader == null)
        {
            InputDirection = Vector3.zero;
            return;
        }

        Vector2 move = InputReader.MoveInput;
        InputDirection = new Vector3(move.x, 0f, move.y).normalized;

        // Remember last direction we were moving in
        if (InputDirection.sqrMagnitude > 0.001f)
        {
            LastMoveDirection = InputDirection;
        }

        if (Animator != null)
        {
            Animator.SetFloat("Speed", move.magnitude);
            Animator.SetFloat("MoveX", move.x);
            Animator.SetFloat("MoveZ", move.y);
        }
    }

    // This is the ONLY way states should change state
    public void SwitchState(PlayerBaseState newState)
    {
        if (newState == null) return;

        currentState?.ExitState(this);
        currentState = newState;
        currentState.EnterState(this);
    }

    // Helper function used by movement states
    public void Move(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.0001f)
            return;

        Vector3 velocity = direction * moveSpeed;
        Vector3 newPos = Rb.position + velocity * Time.fixedDeltaTime;
        newPos.y = Rb.position.y;   // keep same height

        Rb.MovePosition(newPos);
    }

    public void FaceHorizontal(float xInput)
    {
        // Ignore if no left/right input
        if (Mathf.Abs(xInput) < 0.01f || SpriteRoot == null)
            return;

        // Decide direction: -1 (left) or +1 (right)
        float dir = Mathf.Sign(xInput);   // -1 if xInput < 0, +1 if > 0

        // Take current scale and only change the sign of X
        Vector3 scale = SpriteRoot.localScale;
        scale.x = Mathf.Abs(scale.x) * dir;
        SpriteRoot.localScale = scale;
    }
}
