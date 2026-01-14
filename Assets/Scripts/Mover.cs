using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _moveLowSpeed = 1f;
    
    public float MoveSpeed => _moveSpeed;
    public Vector2 MoveDirection => _currentMoveDirection;

    private Rigidbody2D _rigidbody;
    private Vector2 _currentMoveDirection;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _currentMoveDirection = Vector2.zero;
    }

    public void Move(Vector2 vector, bool onGround)
    {
        float speed = _moveLowSpeed;

        if (onGround)
            speed = _moveSpeed;

        _currentMoveDirection = vector.normalized;
        _rigidbody.MovePosition(_rigidbody.position + (vector * speed * Time.deltaTime));
    }

    public Vector2 GetRigidbodyVelocity()
    {
        return _rigidbody.linearVelocity;
    }
}