using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SmoothAbilityBar : MonoBehaviour
{
    [SerializeField] private Ability _ability;
    
    private Slider _slider;
    
    private float _thresholdValue = 0.0001f;
    private float _target;
    private float _speed;
    
    private Coroutine _animateCoroutine;
    
    public float MaxValue => _slider.maxValue;
    public float MinValue => _slider.minValue;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
    }

    private void Start()
    {
        _slider.value = MaxValue;
        
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void SetValue(float target, float duration)
    {
        _target = target;
        
        _speed = Mathf.Abs(_slider.value - target) / duration;
        
        StopAnimate();

        _animateCoroutine = StartCoroutine(Animate());
    }
    
    private IEnumerator Animate()
    {
        while (Mathf.Abs(_slider.value - _target) > _thresholdValue)
        {
            _slider.value = Mathf.MoveTowards(_slider.value, _target, _speed * Time.deltaTime);

            yield return null;
        }
        
        _slider.value = _target;
        _animateCoroutine = null;
    }
    
    private void StopAnimate()
    {
        if (_animateCoroutine != null)
        {
            StopCoroutine(_animateCoroutine);
            _animateCoroutine = null;
        }
    }
}