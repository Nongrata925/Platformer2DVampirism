using UnityEngine;

public class AbilityArea : MonoBehaviour
{
    [SerializeField] private float _radius;
    [SerializeField] private LayerMask _enemyLayer;

    private int _maxColliders = 5;
    
    private Collider2D[] _hitColliders;

    private void Awake()
    {
        _hitColliders = new Collider2D[_maxColliders];
    }

    public bool TryFindClosestEnemy(out IDamagebale damagebale)
    {
        int colliders = Physics2D.OverlapCircleNonAlloc(transform.position, _radius, _hitColliders, _enemyLayer);

        IDamagebale closestTarget = null;

        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < colliders; i++)
        {
            if (_hitColliders[i].TryGetComponent(out IDamagebale target))
            {
                float distance = (transform.position - _hitColliders[i].transform.position).sqrMagnitude;

                if (distance < closestDistance)
                {
                    closestTarget = target;
                    closestDistance = distance;
                }
            }
        }
        
        damagebale = closestTarget;
        
        return closestTarget != null;
    }
}
