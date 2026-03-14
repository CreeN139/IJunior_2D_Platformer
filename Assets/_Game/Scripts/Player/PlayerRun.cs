using UnityEngine;

[RequireComponent(typeof(InputHandler), typeof(GroundChecker), typeof(PlayerMovement))]
public class PlayerRun : MonoBehaviour
{
    [SerializeField] private float _boostedSpeed;
    private InputHandler _inputHandler;
    private GroundChecker _groundChecker;
    private PlayerMovement _playerMovement;

    private void Awake()
    {
        _inputHandler = GetComponent<InputHandler>();
        _groundChecker = GetComponent<GroundChecker>();
        _playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (_inputHandler.Run && _groundChecker.IsGrounded)
        {
            _playerMovement.ChangeSpeed(_boostedSpeed);
        }
        else
        {
            if (_playerMovement.Speed != _playerMovement.DefaultSpeed)
            {
                _playerMovement.ChangeSpeed(_playerMovement.DefaultSpeed);
            }
        }
    }
}
