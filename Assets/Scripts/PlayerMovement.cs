using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private new Camera camera;
    private Rigidbody2D rigidBody;
    
    private Vector2 velocity;
    private float inputAxis;
    public float moveSpeed = 8f;
    public float movementResponsiveness = 10f;
    public float maxJumpHeight = 5f;
    public float maxJumpTime = 1f;
    public float JumpForce => (2f * maxJumpHeight) / (maxJumpTime / 2f);
    public float gravity => (-2f * maxJumpHeight) / Mathf.Pow((maxJumpTime / 2f),2);
    public bool grounded { get; private set; }
    public bool jumping { get; private set; }
    
    private InputAction jumpAction;
    private InputActionMap playerActionMap;
    private InputAction moveAction;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        camera = Camera.main;
        playerActionMap = new InputActionMap("Player");

        moveAction = playerActionMap.AddAction("Move");
        moveAction.AddCompositeBinding("2DVector")
        .With("Left", "<Keyboard>/a")
        .With("Right", "<Keyboard>/d")
        .With("Left", "<Keyboard>/leftArrow")
        .With("Right", "<Keyboard>/rightArrow");
        
jumpAction = playerActionMap.AddAction("Jump", binding: "<Keyboard>/w|<Keyboard>/upArrow|<Keyboard>/space");

    }

    private void OnEnable()
    {
        //Move.Enable();
        playerActionMap.Enable();
        
    }

    private void OnDisable()
    {
        //Move.Disable();
    playerActionMap.Disable();
    }
    private void Update()
    {
        HorizontalMovement();
        grounded = rigidBody.Raycast(Vector2.down);
        if (grounded) {
            GroundedMovement();
        }
        ApplyGravity();
    }
 
    private void HorizontalMovement()
    {
        
        inputAxis = moveAction.ReadValue<Vector2>().x;
        float targetVelocityX = inputAxis * moveSpeed;
        float maxSpeedChange = movementResponsiveness * Time.deltaTime;
        velocity.x = Mathf.MoveTowards(velocity.x, targetVelocityX, maxSpeedChange);
    }

    private void GroundedMovement()
    {
        velocity.y = Mathf.Max(velocity.y, 0f);
        jumping = velocity.y > 0f;
        if (jumpAction.triggered)
        {
            velocity.y = JumpForce;
            jumping = true;
        }
    }

    private void ApplyGravity()
    {
        bool falling = velocity.y < 0f || jumpAction.ReadValue<float>() == 0;
        float multiplier = falling ? 2f : 1f;

        velocity.y += gravity * multiplier * Time.deltaTime;
        velocity.y = Mathf.Max(velocity.y, gravity / 2f);
    }

    private void FixedUpdate()
    {
        Vector2 position = rigidBody.position;
        position += velocity * Time.fixedDeltaTime;
        Vector2 leftEdge = camera.ScreenToWorldPoint(Vector2.zero);
        Vector2 rightEdge = camera.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        position.x = Mathf.Clamp(position.x, leftEdge.x + 6.9f, rightEdge.x - 6.9f);

        rigidBody.MovePosition(position);
    }
}
