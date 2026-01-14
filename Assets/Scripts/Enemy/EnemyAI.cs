using UnityEngine;
using UnityEngine.EventSystems;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private State _startingState;
    [SerializeField] private float _maxRoamingTimer = 2f;
    [SerializeField] private float _maxIdleTimer = 3f;
    [SerializeField] private EnemyVisualizer _visualizer;
    [SerializeField] private Patrol _patrol;
    [SerializeField] private EnemyMover _enemyMover;

    private State _state;
    private float _timer;
    private Vector2 _roamingTargetPosition;
    private Vector2 _zeroVector = new Vector2(0, 0);
    private bool _isRunning = false;

    private void Awake()
    {
        _state = _startingState;
    }

    private void Start()
    {
        _roamingTargetPosition = _patrol.GetRoamingPosition();
    }

    private enum State
    {
        Idle,
        Roaming
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        switch (_state)
        {
            default:
            case State.Idle:
                Idle();
                break;

            case State.Roaming:
                Roaming();
                break;
        }
    }

    private void Roaming()
    {
        if (_roamingTargetPosition == _zeroVector)
        {
            _roamingTargetPosition = _patrol.GetRoamingPosition();
            ChangeFacingDirection(transform.position, _roamingTargetPosition);
            _isRunning = true;
            _visualizer.SwitchAnimation(_isRunning);
            _enemyMover.SetTargetPosition(_roamingTargetPosition);
        }

        if (_timer >= _maxRoamingTimer)
        {
            _enemyMover.SetTargetPosition(transform.position);
            _state = State.Idle;
            _timer = 0;
            _roamingTargetPosition = _zeroVector;
        }
    }

    private void Idle()
    {
        _isRunning = false;
        _visualizer.SwitchAnimation(_isRunning);

        if (_timer >= _maxIdleTimer)
        {
            _state = State.Roaming;
            _timer = 0;
        }
    }

    private void ChangeFacingDirection(Vector3 currentPosition, Vector3 targetPosition)
    {
        if (currentPosition.x < targetPosition.x)
        {
            _visualizer.GoLeft();
        }
        else
        {
            _visualizer.GoRight();
        }
    }
}