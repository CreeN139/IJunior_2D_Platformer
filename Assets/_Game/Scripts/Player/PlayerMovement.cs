using UnityEngine;

[RequireComponent (typeof(InputHandler), typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed;
    private InputHandler _inputHandler;
    private Rigidbody2D _rigidbody;

    public float DefaultSpeed { get; private set; }
    public float Speed => _speed;

    private void Awake()
    {
        _inputHandler = GetComponent<InputHandler>();
        _rigidbody = GetComponent<Rigidbody2D>();
        DefaultSpeed = _speed;
    }

    private void FixedUpdate()
    {
        float movement = _inputHandler.Horizontal;
        _rigidbody.linearVelocity = new Vector2(movement * _speed, _rigidbody.linearVelocityY);
    }

    public void ChangeSpeed(float speed)
    {
        _speed = speed;
    }
}
