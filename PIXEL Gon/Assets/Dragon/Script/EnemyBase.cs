using System.Collections;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public GameObject _tower;
    public Rigidbody2D _rb;
    public Tower _towerHealth;
    public EnemyManager _enemyManager;
    public WallHealth _wallHealth;
    public Expmanager _expmanager;
    public Transform _target;
    public Animator _animator;
    public float _speed = 5f;
    [SerializeField] SpriteRenderer _spriteRenderer;
    public float _health = 5f;



    [SerializeField] int _expDrop;

    [SerializeField] AudioClip _deathSFX;
    
    private float _previousHealth;
    private float _targetTimer;
    private const float _targetRefreshRate = 0.25f;



    protected virtual void Start()
    {
        _previousHealth = _health;
        FindTarget();
        _animator = GetComponent<Animator>();
        _enemyManager = FindFirstObjectByType<EnemyManager>();
        _towerHealth = FindFirstObjectByType<Tower>();
        _expmanager = FindFirstObjectByType<Expmanager>();
    }

    protected virtual void Update()
    {
        _targetTimer += Time.deltaTime;

        if (_targetTimer >= _targetRefreshRate)
        {
            FindTarget();
            _targetTimer = 0f;
        }
        _wallHealth = FindAnyObjectByType<WallHealth>();

        FaceTarget();

        if (_previousHealth > _health)
        {
            StartCoroutine(FlashRed());
            _previousHealth = _health;
        }

        if (_health <= 0)
        {
            AudioSource.PlayClipAtPoint(_deathSFX, transform.position);
            _enemyManager.EnemyDeathCount();
            //_expmanager.GainExp(_expDrop);
            Debug.Log("Death");
            Destroy(gameObject);
        }
    }

    protected virtual void FixedUpdate()
    {

        if (_target == null) return;

        Vector2 _direction =
            (_target.position - transform.position).normalized;

        _rb.linearVelocity = _direction * _speed;
    }

    protected virtual void FindTarget()
    {

        GameObject[] _walls = GameObject.FindGameObjectsWithTag("Wall");

        float _towerDistance =
            Vector2.Distance(transform.position, _tower.transform.position);

        GameObject _wall = null;
        float _wallDistance = Mathf.Infinity;

        foreach (GameObject wall in _walls)
        {
            if (wall == null) continue;

            float _distance =
                Vector2.Distance(transform.position, wall.transform.position);

            if (_distance < _wallDistance)
            {
                _wallDistance = _distance;
                _wall = wall;
            }
        }

        if (_wall != null && _wallDistance < _towerDistance)
        {
            _target = _wall.transform;
        }
        else
        {
            _target = _tower.transform;
        }
    }
    protected void FaceTarget()
    {
        if (_target == null) return;

        if (_target.position.x > transform.position.x)
        {
            transform.localScale = Vector3.one;
        }
        else
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }


    public IEnumerator FlashRed()
    {
        _spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        _spriteRenderer.color = Color.white;
    }



}