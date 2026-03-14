using UnityEngine;

[RequireComponent (typeof(Rigidbody2D))]
public class GroundChecker : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    private float _groundAllowDistance = 0.01f;
    private bool _isGrounded;

    public bool IsGrounded => _isGrounded;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        CheckGround();
    }

    private void CheckGround()
    {
        if (Mathf.Abs(_rigidbody.linearVelocityY) < _groundAllowDistance)
        {
            _isGrounded = true;   
        }
        else
        {
            _isGrounded = false;
        }
    }
}
