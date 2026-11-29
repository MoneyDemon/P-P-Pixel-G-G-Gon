using Unity.VisualScripting;
using UnityEngine;

public class ShootingEnemy : EnemyBase
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Transform _firePoint;

    [SerializeField] private float _shootRange = 5f;
    [SerializeField] private float _fireRate = 1f;

    private float _fireTimer;
    protected override void Update()
    {
        base.Update();
        if (_health <= 0)
        {
            _enemyManager.EnemyDeathCount();
            _expmanager.GainExp(2);
            Destroy(gameObject);
            Debug.Log("Shooting Enemy Down");
        }
    }
    protected override void FixedUpdate()
    {
        if (_target == null) return;

        float _distance =
            Vector2.Distance(transform.position, _target.position);

        if (_distance <= _shootRange)
        {
            _rb.linearVelocity = Vector2.zero;

            _fireTimer += Time.fixedDeltaTime;

            if (_fireTimer >= _fireRate)
            {
                Shoot();
                _fireTimer = 0f;
            }
        }
        else
        {
            Vector2 _direction =
                (_target.position - transform.position).normalized;

            _rb.linearVelocity = _direction * _speed;
        }
    }

    private void Shoot()
    {
        GameObject _bullet = Instantiate(
            _bulletPrefab,
            _firePoint.position,
            Quaternion.identity);

        _bullet.GetComponent<EnemyBullet>()
            .SetTarget(_target);
        Debug.Log($"Shooting at {_target.name}");
    }

    
}
