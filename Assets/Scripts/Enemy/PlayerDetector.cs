using UnityEngine;

public class PlayerDetector : MonoBehaviour
{
    [SerializeField] private float _radius;
    [SerializeField] private LayerMask _playerLayer;

    private int _maxColliders = 5;

    private Vector2 _playerPosition;

    private Collider2D[] _hitColliders;

    private void Awake()
    {
        _hitColliders = new Collider2D[_maxColliders];
    }

    public bool DetectPlayer()
    {
        int colliders = Physics2D.OverlapCircleNonAlloc(transform.position, _radius, _hitColliders, _playerLayer);

        for (int i = 0; i < colliders; i++)
        {
            if (_hitColliders[i].TryGetComponent(out Player player))
            {
                _playerPosition = player.transform.position;
                
                return true;
            }
        }
        
        _playerPosition = Vector2.zero;
        
        return false;
    }

    public Vector2 GetDirectionToPlayer()
    {
        Vector2 currentPosition = transform.position;
        Vector2 direction = (_playerPosition - currentPosition).normalized;
        
        return direction;
    }
    
    public Vector2 GetPlayerPosition()
    {
        return _playerPosition;
    }
}