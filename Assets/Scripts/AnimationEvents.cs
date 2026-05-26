using System;
using UnityEngine;

public class AnimationEvents : MonoBehaviour
{
    public event Action Attacking;

    private void InvokeAttackingEvent()
    {
        Attacking?.Invoke();
    }
}
