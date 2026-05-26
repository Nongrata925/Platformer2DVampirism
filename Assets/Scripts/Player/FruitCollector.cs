using System;
using UnityEngine;

public class FruitCollector : MonoBehaviour
{
    public event Action<int> HealFruitCollected;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Fruit fruit))
        {
            fruit.Collect();
        }

        if (other.TryGetComponent(out HealFruit healFruit))
        {
            healFruit.Collect();
            HealFruitCollected?.Invoke(healFruit.HealAmount);
        }
    }
}
