using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Mover _mover;
    [SerializeField] private Jumper _jumper;
    [SerializeField] private GroundDetector _groundDetector;
    [SerializeField] private PlayerVisualizer _visualizer;
    [SerializeField] private Inventory _inventory;

    private bool _isRunning = false;
    private bool _isJumping = false;
    private bool _isFalling = false;

    private Vector2 _moveDirection;

    private void Start()
    {
        _inputReader.OnJump += OnJump;
    }

    private void FixedUpdate()
    {
        _moveDirection = _inputReader.GetMoveDirection();
        _mover.Move(_moveDirection, _groundDetector.IsGround);
    }

    private void Update()
    {
        ResetState();

        if (!_groundDetector.IsGround)
        {
            if (_mover.GetRigidbodyVelocity().y > 0)
                _isJumping = true;
            else
                _isFalling = true;
        }
        else
        {
            if (_moveDirection == Vector2.left || _moveDirection == Vector2.right)
                _isRunning = true;

            if (_moveDirection == Vector2.left)
                _visualizer.GoLeft();
            else
                _visualizer.GoRight();
        }

        SwitchAnimation();
    }

    private void OnDestroy()
    {
        _inputReader.OnJump -= OnJump;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Apple>(out var apple))
        {
            _inventory.Take(apple);
        }
    }

    private void OnJump()
    {
        if (_groundDetector.IsGround)
        {
            _jumper.Jump(_mover.MoveDirection, _mover.MoveSpeed);
        }
    }

    private void SwitchAnimation()
    {
        _visualizer.SwitchAnimation(_isRunning, _isJumping, _isFalling);
    }

    private void ResetState()
    {
        _isRunning = false;
        _isJumping = false;
        _isFalling = false;
    }
}