using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rotator))]
public class EnemyVisualizer : MonoBehaviour
{
    private const string IsRunning = "IsRunning";

    [SerializeField] private Rotator _rotator;

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rotator = GetComponent<Rotator>();
    }

    public void SwitchAnimation(bool isRunning)
    {
        _animator.SetBool(IsRunning, isRunning);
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