using UnityEngine;

public class HealFruit : MonoBehaviour
{
    public int HealAmount { get; private set; } = 20;

    public void Collect()
    {
        gameObject.SetActive(false);
    }
}
