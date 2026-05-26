using System;
using System.Collections;
using UnityEngine;

public class Ability : MonoBehaviour
{
    [SerializeField] private AbilityArea _abilityArea;
    [SerializeField] private Health _health;

    private bool _isActivated;
    private bool _isCooldown;

    private int _damagePerTick = 10;
    private int _healPerTick = 10;
    
    private float _durationTime = 6f;
    private float _cooldownDurationTime = 4f;
    private float _tickIntervalTime = 1f;
    
    private Coroutine _durationCoroutine;
    private Coroutine _effectCoroutine;
    private Coroutine _cooldownCoroutine;
    
    public event Action<float> Activated;
    public event Action<float> CooldownStarted;
    public event Action CooldownFinished;

    private void OnEnable()
    {
        _health.Died += StopAbilityCoroutines;
    }

    private void OnDisable()
    {
        _health.Died -= StopAbilityCoroutines;
    }

    public void Activate()
    {
        if (_isActivated || _isCooldown)
        {
            return;
        }
        
        UseSkill();
    }

    private void UseSkill()
    {
        _isActivated = true;
        
        _durationCoroutine = StartCoroutine(ActivateSkill());
        _effectCoroutine = StartCoroutine(ActivateSkillEffect());
    }

    private IEnumerator ActivateSkill()
    {
        var duration = new WaitForSeconds(_durationTime);
        
        Activated?.Invoke(_durationTime);

        yield return duration;
        
        _isActivated = false;
        
        _cooldownCoroutine = StartCoroutine(Cooldown());
    }

    private IEnumerator ActivateSkillEffect()
    {
        var tickInterval = new WaitForSeconds(_tickIntervalTime);
        
        while (_isActivated)
        {
            if (_abilityArea.TryFindClosestEnemy(out IDamagebale enemy))
            {
                enemy.TakeDamage(_damagePerTick);
                _health.Increase(_healPerTick);
            }

            yield return tickInterval;
        }
    }

    private IEnumerator Cooldown()
    {
        var cooldownDuration = new WaitForSeconds(_cooldownDurationTime);
        
        _isCooldown = true;
        
        CooldownStarted?.Invoke(_cooldownDurationTime);
        
        yield return cooldownDuration;
        
        CooldownFinished?.Invoke();
        
        _isCooldown = false;
    }

    private void StopAbilityCoroutines()
    {
        if (_durationCoroutine != null)
        {
            StopCoroutine(_durationCoroutine);
            _durationCoroutine = null;
        }

        if (_effectCoroutine != null)
        {
            StopCoroutine(_effectCoroutine);
            _effectCoroutine = null;
        }

        if (_cooldownCoroutine != null)
        {
            StopCoroutine(_cooldownCoroutine);
            _cooldownCoroutine = null;
        }
        
        _isActivated = false;
        _isCooldown = false;
    }
}