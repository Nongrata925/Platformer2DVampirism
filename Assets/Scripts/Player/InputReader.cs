using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const string Horizontal = nameof(Horizontal);

    private bool _isJump;
    private bool _isAttack;
    private bool _isAbility;

    public float Direction { get; private set; }

    private void Update()
    {
        Direction = Input.GetAxis(Horizontal);

        if (Input.GetKeyDown(KeyCode.Space))
            _isJump = true;

        if (Input.GetKeyDown(KeyCode.Mouse0))
            _isAttack = true;
        
        if(Input.GetKeyDown(KeyCode.Mouse1))
            _isAbility = true;
    }

    public bool GetIsJump() =>
        GetBoolAsTrigger(ref _isJump);

    public bool GetIsAttack() =>
        GetBoolAsTrigger(ref _isAttack);

    public bool GetIsAbility() =>
        GetBoolAsTrigger(ref _isAbility);

    private bool GetBoolAsTrigger(ref bool value)
    {
        bool localValue = value;
        value = false;
        return localValue;
    }
}