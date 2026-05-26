using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private float _radius;
    
    private int _maxColliders = 5;

    private Collider2D[] _hitColliders;

    private void Awake()
    {
        _hitColliders = new Collider2D[_maxColliders];
    }
    
    public IDamagebale TryHitTarget()
    {
        int colliders = Physics2D.OverlapCircleNonAlloc(transform.position, _radius, _hitColliders, _enemyLayer);

        for (int i = 0; i < colliders; i++)
        {
            if (_hitColliders[i].TryGetComponent(out IDamagebale enemy))
            {
                return enemy;
            }
        }
        
        return null;
    }
}