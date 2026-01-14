using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rotator))]
public class PlayerVisualizer : MonoBehaviour
{
    private const string IsRunning = "IsRunning";
    private const string IsJumping = "IsJumping";
    private const string IsFalling = "IsFalling";

    [SerializeField] private Player _player;
    [SerializeField] private Rotator _rotator;

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rotator = GetComponent<Rotator>();
    }

    public void SwitchAnimation(bool isRunning, bool isJumping, bool isFalling)
    {
        _animator.SetBool(IsRunning, isRunning);
        _animator.SetBool(IsJumping, isJumping);
        _animator.SetBool(IsFalling, isFalling);
    }

    public void GoLeft()
    {
        _rotator.Rotate(true);
    }

    public void GoRight()
    {
        _rotator.Rotate(false);
    }
}