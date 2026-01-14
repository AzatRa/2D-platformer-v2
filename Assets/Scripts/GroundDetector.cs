using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GroundDetector : MonoBehaviour
{
    private const string Ground = "Ground";

    public bool IsGround { get; private set; }

    private float _rayDistance = 0.2f;
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(_rigidbody.position, Vector2.down, _rayDistance, LayerMask.GetMask(Ground));

        if (hit.collider != null)
        {
            IsGround = true;

        }
        else
        {
            IsGround = false;
        }
    }
}
