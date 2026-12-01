using UnityEngine;

public class RobotStability : MonoBehaviour, IRobotStability
{
    private const float MeleeStabilityMultiplier = 1.1f;
    private const float MeleeRegenMultiplier = 1.2f;

    private ICharacterAnimator _animator;
    private IRobotData _data;
    private IHealth _health;
    private Attacker _attacker;
    private IRobotUpgrader _upgrader;

    private float _maxStability;
    private float _currentStability;
    private float _regenPerSecond;
    private bool _isDead;

    private void Awake()
    {
        _health = GetComponent<IHealth>();
        _attacker = GetComponent<Attacker>();
        _upgrader = GetComponent<IRobotUpgrader>();
    }

    private void OnEnable()
    {
        if (_health != null)
            _health.Died += OnDied;

        if (_attacker != null)
            _attacker.AttackEnding += OnAttackEnding;

        if (_upgrader != null)
            _upgrader.Upgraded += OnUpgraded;
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.Died -= OnDied;

        if (_attacker != null)
            _attacker.AttackEnding -= OnAttackEnding;

        if (_upgrader != null)
            _upgrader.Upgraded -= OnUpgraded;
    }

    private void Start()
    {
        var robot = GetComponent<IRobot>();
        _data = robot.Data;
        _animator = robot.Animator;

        RecalculateStability();
        _currentStability = _maxStability;
    }

    private void Update()
    {
        if (_currentStability >= _maxStability)
            return;

        _currentStability = Mathf.Min(_maxStability, _currentStability + _regenPerSecond * Time.deltaTime);
    }

    public void TryLostStability(float damage)
    {
        if (_isDead || _data == null || _maxStability <= 0f || damage <= 0f)
            return;

        _currentStability -= GetStabilityLoss(damage);

        if (_currentStability > 0f)
            return;

        _currentStability = _maxStability;
        _animator.TakeDamageTrigger();
    }

    private void OnAttackEnding()
    {
        _currentStability = _maxStability;
    }

    private void OnUpgraded()
    {
        RecalculateStability();
        _currentStability = _maxStability;
    }

    private void OnDied()
    {
        _isDead = true;
    }

    private void RecalculateStability()
    {
        if (_data == null)
            return;

        bool isMelee = _data.AttackType == AttackType.Melee;

        float stabilityMultiplier = isMelee ? MeleeStabilityMultiplier : 1f;
        float regenMultiplier = isMelee ? MeleeRegenMultiplier : 1f;

        _maxStability = _data.GetTotalStability() * stabilityMultiplier;
        _regenPerSecond = _data.PoisePerSecond * _data.RobotLevel * regenMultiplier;
    }

    private float GetStabilityLoss(float damage)
    {
        return _maxStability * damage / (damage + _maxStability);
    }
}
