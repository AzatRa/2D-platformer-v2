using UnityEngine;

public class Patrol : MonoBehaviour
{
    [SerializeField] private float _maxRoamingDistance = 3f;
    [SerializeField] private float _minRoamingDintance = 1f;

    private Vector2 _startPosition;

    private void Awake()
    {
        _startPosition = transform.position;
    }

    public Vector2 GetRoamingPosition()
    {
        float minValue = -1;
        float maxValue = 1;

        Vector2 direction = new Vector2(Random.Range(minValue, maxValue), 0).normalized;
        Vector2 position = _startPosition + direction * Random.Range(_minRoamingDintance, _maxRoamingDistance + 1);
        return position;
    }
}