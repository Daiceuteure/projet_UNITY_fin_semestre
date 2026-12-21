using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{

    [SerializeField] private Camera cam;
    private Rigidbody _rb;

    

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _sprintAction;

    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _sprintMult = 2f;
    [SerializeField] private float _jumpForce = 5f;

    private PlayerAnimationController _animations;

    private Vector2 input = Vector2.zero;
    private Vector2 inputValue;
    private Vector3 move = Vector3.zero;

    private Vector2 GetInput()
    {
        input = _moveAction.ReadValue<Vector2>();
        move = new Vector3(input.x, 0f, input.y);
        move = cam.transform.TransformDirection(move);
        return input;
    }

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");
        _sprintAction = InputSystem.actions.FindAction("Sprint");
        _animations = GetComponent<PlayerAnimationController>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        inputValue = GetInput();
        _animations.SetWalking(inputValue.sqrMagnitude > 0.01f);
        Vector3 velocity = move * _moveSpeed;
        if (_sprintAction.IsPressed())
        {
            velocity *= _sprintMult;
            _animations.SetRunning(true);
        }
        if (_sprintAction.WasReleasedThisFrame())
        {
            _animations.SetRunning(false);
        }
        velocity.y = _rb.linearVelocity.y;
        _rb.linearVelocity = velocity;

        if(_jumpAction.WasPressedThisFrame() && IsGrounded())
        {
            _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        }

        if (_rb.position.y < -75f)
        {
            _rb.position = new Vector3(0f, 1.10f, -3f);
        }
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }
}
