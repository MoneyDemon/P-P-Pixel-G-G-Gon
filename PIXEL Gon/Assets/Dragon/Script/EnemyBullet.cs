using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] float _speed = 10f;
    [SerializeField] float _damage = 5f;
    private Tower _towerHealth;
    private Transform _target;
    private WallHealth _wallHealth;


    public void SetTarget(Transform _newTarget)
    {
        _target = _newTarget;
    }

    private void Start()
    {
        _towerHealth = GetComponent<Tower>();
        _wallHealth = GetComponent<WallHealth>();
    }
    private void Update()
    {
        if (_target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 _direction = (_target.position - transform.position).normalized;

        float _angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, _angle);

        transform.position = Vector2.MoveTowards(
            transform.position,
            _target.position,
            _speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Tower _tower = collision.gameObject.GetComponent<Tower>();

        if (_tower != null)
        {
            _tower._towerHealth -= _damage;
            Destroy(gameObject);
            return;
        }

        WallHealth _wall = collision.gameObject.GetComponent<WallHealth>();

        if (_wall != null)
        {
            _wall._health -= _damage;
            Destroy(gameObject);
        }
    }
}