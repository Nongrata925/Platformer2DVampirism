using UnityEngine;

[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(Rotator))]
[RequireComponent(typeof(Patroller))]
[RequireComponent(typeof(EnemyAnimator))]
[RequireComponent(typeof(PlayerDetector))]
[RequireComponent(typeof(Health))]
public class Enemy : MonoBehaviour, IDamagebale
{
    [SerializeField] private Attacker _attacker;
    [SerializeField] private AnimationEvents _hitEvent;

    private Mover _mover;
    private Rotator _rotator;
    private Patroller _patroller;
    private EnemyAnimator _animator;
    private PlayerDetector _playerDetector;
    private Health _health;

    private float _attackRange = 3f;
    private float _sqrAttackRange;

    private int _damage = 25;

    private Vector2 _currentDirection;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
        _rotator = GetComponent<Rotator>();
        _patroller = GetComponent<Patroller>();
        _animator = GetComponent<EnemyAnimator>();
        _playerDetector = GetComponent<PlayerDetector>();
        _health = GetComponent<Health>();

        _sqrAttackRange = _attackRange * _attackRange;
    }

    private void OnEnable()
    {
        _hitEvent.Attacking += OnHit;
        _health.Died += Die;
    }

    private void OnDisable()
    {
        _hitEvent.Attacking -= OnHit;
        _health.Died -= Die;
    }

    private void FixedUpdate()
    {
        if (_currentDirection == Vector2.zero)
        {
            _mover.StopMove();
        }
        else
        {
            _mover.Move(_currentDirection.x);
        }
    }

    private void Update()
    {
        if (_playerDetector.DetectPlayer())
        {
            Chase();
        }
        else
        {
            Patrol();
        }

        if (IsAttackZone())
        {
            Attack();
        }
        else
        {
            StopAttack();
        }

        if (_currentDirection != Vector2.zero)
        {
            _animator.StartMoveAnimation();
            _rotator.Rotate(_currentDirection.x);
        }
        else
        {
            _animator.StopMoveAnimation();
        }
    }
    
    public void TakeDamage(int damage)
    {
        _health.Decrease(damage);
    }

    private void Patrol()
    {
        _currentDirection = _patroller.GetDirection();
    }

    private void Chase()
    {
        _currentDirection = _playerDetector.GetDirectionToPlayer();
    }

    private void Attack()
    {
        _currentDirection = Vector2.zero;
        _animator.StartAttackAnimation();
    }

    private void StopAttack()
    {
        _animator.StopAttackAnimation();
    }

    private void OnHit()
    {
        IDamagebale enemy = _attacker.TryHitTarget();

        if (enemy != null)
        {
            enemy.TakeDamage(_damage);
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    private bool IsAttackZone()
    {
        return GetDistanceToPlayer() <= _sqrAttackRange;
    }

    private float GetDistanceToPlayer()
    {
        Vector2 position = transform.position;
        Vector2 playerPosition = _playerDetector.GetPlayerPosition();
        return (playerPosition - position).sqrMagnitude;
    }
}