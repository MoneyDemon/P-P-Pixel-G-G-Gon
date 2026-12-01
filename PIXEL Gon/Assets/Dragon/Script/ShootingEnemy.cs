using Unity.VisualScripting;
using UnityEngine;

public class ShootingEnemy : EnemyBase
{
    [SerializeField] GameObject _bulletPrefab;
    [SerializeField] Transform _firePoint;

    [SerializeField] float _shootRange = 5f;
    [SerializeField] float _fireRate = 1f;

    

    

    private float _fireTimer;
    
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
            _animator.SetBool("isShooting", false);
            Vector2 _direction =
                (_target.position - transform.position).normalized;

            _rb.linearVelocity = _direction * _speed;
        }
    }

    private void Shoot()
    {
        
        _animator.SetBool("isShooting", true);
        GameObject _bullet = Instantiate(
            _bulletPrefab,
            _firePoint.position,
            Quaternion.identity);

        _bullet.GetComponent<EnemyBullet>()
            .SetTarget(_target);
        Debug.Log($"Shooting at {_target.name}");
    }

    
}
