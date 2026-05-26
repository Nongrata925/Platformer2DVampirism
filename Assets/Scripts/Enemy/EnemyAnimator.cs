using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyAnimator : MonoBehaviour
{
    private Animator _animator;
    
    private readonly int _isMovingKeyHash = Animator.StringToHash("IsMoving");
    private readonly int _isAttackingKeyHash = Animator.StringToHash("IsAttacking");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void StartMoveAnimation()
    {
        _animator.SetBool(_isMovingKeyHash, true);
    }

    public void StopMoveAnimation()
    {
        _animator.SetBool(_isMovingKeyHash, false);
    }

    public void StartAttackAnimation()
    {
        _animator.SetBool(_isAttackingKeyHash, true);
    }

    public void StopAttackAnimation()
    {
        _animator.SetBool(_isAttackingKeyHash, false);
    }
}
