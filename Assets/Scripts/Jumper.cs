using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Jumper : MonoBehaviour
{
    [SerializeField] private float _jumpForce = 30000f;

    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    public void Jump(Vector2 moveDirection, float moveSpeed)
    {
        _rigidbody.AddForce(new Vector2(moveDirection.x * moveSpeed, _jumpForce));
    }
}
