using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private GroundDetector _groundDetector;

    private Rigidbody2D _rigidbody;
    private Vector2 _targetPosition;
    private float _minDistance = 0.1f;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (_targetPosition != _rigidbody.position && _groundDetector.IsGround)
        {
            Vector2 direction = (_targetPosition - _rigidbody.position).normalized;
            float distance = Vector2.Distance(_rigidbody.position, _targetPosition);

            if (distance > _minDistance)
            {
                _rigidbody.MovePosition(_rigidbody.position + (direction * _moveSpeed * Time.fixedDeltaTime));
            }
        }
    }

    public void SetTargetPosition(Vector2 targetPosition)
    {
        _targetPosition = new Vector2(targetPosition.x, _rigidbody.position.y);
    }
}