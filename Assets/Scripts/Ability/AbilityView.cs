using UnityEngine;

public class AbilityView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _visualRadius;
    [SerializeField] private SmoothAbilityBar _abilityBar;
    [SerializeField] private Ability _ability;

    private void Start()
    {
        _visualRadius.enabled = false;
    }

    private void OnEnable()
    {
        _ability.Activated += OnActivate;
        _ability.CooldownStarted += OnCooldown;
        _ability.CooldownFinished += OnCooldownFinished;
    }

    private void OnDisable()
    {
        _ability.Activated -= OnActivate;
        _ability.CooldownStarted -= OnCooldown;
        _ability.CooldownFinished -= OnCooldownFinished;
    }

    private void OnActivate(float duration)
    {
        _visualRadius.enabled = true;
        _abilityBar.Show();
        
        _abilityBar.SetValue(_abilityBar.MinValue, duration);
    }

    private void OnCooldown(float duration)
    {
        _visualRadius.enabled = false;
        
        _abilityBar.SetValue(_abilityBar.MaxValue, duration);
    }

    private void OnCooldownFinished()
    {
        _abilityBar.Hide();
    }
}
