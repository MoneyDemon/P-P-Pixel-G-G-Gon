using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _weakEnemy;
    [SerializeField] private GameObject _shootingEnemy;
    [SerializeField] private GameObject _tankEnemy;

    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private EnemyManager _enemyManager;

    private GameObject[] _spawnPattern;

    private int _currentEnemyIndex = 0;
    private float _timer = 1f;

    private void Start()
    {
        _spawnPattern = new GameObject[]
        {
            _weakEnemy,
            _weakEnemy,
            _shootingEnemy,
            _weakEnemy,
            _tankEnemy
        };
    }

    private void Update()
    {
        _timer -= Time.deltaTime;

        if (_enemyManager.CanSpawnEnemy && _timer <= 0f)
        {
            SpawnEnemy();

            _enemyManager.EnemySpawnCount();

            _timer = 1f;
        }
    }

    private void SpawnEnemy()
    {
        Instantiate(
            _spawnPattern[_currentEnemyIndex],
            _spawnPoint.position,
            Quaternion.identity
        );

        _currentEnemyIndex++;

        if (_currentEnemyIndex >= _spawnPattern.Length)
        {
            _currentEnemyIndex = 0;
        }
    }
}