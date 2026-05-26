using UnityEngine;

[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(Rotator))]
[RequireComponent(typeof(Jumper))]
[RequireComponent(typeof(PlayerAnimator))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(FruitCollector))]
[RequireComponent(typeof(Health))]
public class Player : MonoBehaviour, IDamagebale
{
    [SerializeField] private GroundDetector _groundDetector;
    [SerializeField] private AnimationEvents _hitEvent;
    [SerializeField] private Attacker _attacker;
    [SerializeField] private Ability _ability;

    private InputReader _inputReader;
    private Mover _mover;
    private Rotator _rotator;
    private Jumper _jumper;
    private PlayerAnimator _animator;
    private Rigidbody2D _rigidbody;
    private FruitCollector _fruitCollector;
    private Health _health;
    
    private float _fallingThreshold = -0.1f;
    
    private int _damage = 25;

    private void Awake()
    {
        _inputReader = GetComponent<InputReader>();
        _mover = GetComponent<Mover>();
        _rotator = GetComponent<Rotator>();
        _jumper = GetComponent<Jumper>();
        _animator = GetComponent<PlayerAnimator>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _fruitCollector = GetComponent<FruitCollector>();
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        _fruitCollector.HealFruitCollected += OnHealthPickup;
        _hitEvent.Attacking += OnHit;
        _health.Died += Die;
    }

    private void OnDisable()
    {
        _fruitCollector.HealFruitCollected -= OnHealthPickup;
        _hitEvent.Attacking -= OnHit;
        _health.Died -= Die;
    }

    private void FixedUpdate()
    {
        if (_inputReader.Direction != 0)
        {
            _mover.Move(_inputReader.Direction);
        }

        if (_inputReader.GetIsJump() && _groundDetector.IsGrounded())
        {
            _animator.StartJumpAnimation();
            _jumper.Jump();
        }

        if (_inputReader.GetIsAttack() && _groundDetector.IsGrounded())
        {
            _animator.StartAttackingAnimation();
        }

        if (_inputReader.GetIsAbility())
        {
            _ability.Activate();
        }
    }

    private void Update()
    {
        if (IsFalling())
        {
            _animator.StartFallAnimation();
        }
        else if (_groundDetector.IsGrounded())
        {
            _animator.StopFallAnimation();
        }

        if (_inputReader.Direction != 0)
        {
            _animator.StartMoveAnimation();
            _rotator.Rotate(_inputReader.Direction);
        }
        else
        {
            _mover.StopMove();
            _animator.StopMoveAnimation();
        }
    }
    
    public void TakeDamage(int damage)
    {
        _health.Decrease(damage);
    }

    private bool IsFalling()
    {
        return _rigidbody.velocity.y < _fallingThreshold && _groundDetector.IsGrounded() == false;
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    private void OnHealthPickup(int amount)
    {
        _health.Increase(amount);
    }
    
    private void OnHit()
    {
        IDamagebale enemy = _attacker.TryHitTarget();

        if (enemy != null)
        {
            enemy.TakeDamage(_damage);
        }
    }
}