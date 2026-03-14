using UnityEngine;

[RequireComponent (typeof(InputHandler), typeof(Rigidbody2D), typeof(GroundChecker))]
public class PlayerJump : MonoBehaviour
{
    [SerializeField] private float _jumpForce;
    private InputHandler _inputHandler;
    private Rigidbody2D _rigidbody;
    private GroundChecker _groundChecker;

    private void Awake()
    {
        _inputHandler = GetComponent<InputHandler>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _groundChecker = GetComponent<GroundChecker>();
    }

    private void Update()
    {
        if ( _inputHandler.Jump && _groundChecker.IsGrounded)
        {
            _rigidbody.linearVelocityY += _jumpForce;
        }
    }
}
