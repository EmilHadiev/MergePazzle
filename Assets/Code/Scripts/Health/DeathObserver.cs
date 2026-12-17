using UnityEngine;
using Zenject;

public class DeathObserver : MonoBehaviour
{
    [Inject] private readonly IRobotContainer _container;
    [Inject] private readonly ICoinsStorage _coinsStorage;

    private IHealth _health;
    private ICharacterAnimator _animator;
    private IRobot _robot;
    private Collider _collider;
    private RobotTargetSelector _targetSelector;
    private RobotTargetRotator _targetRotator;
    private bool _isDead;

    private void Awake()
    {
        _robot = GetComponent<IRobot>();

        _health = GetComponent<IHealth>();
        _animator = _robot.Animator;
        _collider = GetComponent<Collider>();
        _targetSelector = GetComponent<RobotTargetSelector>();
        _targetRotator = GetComponent<RobotTargetRotator>();
    }

    private void OnEnable()
    {
        _health.Died += OnDied;
    }

    private void OnDisable()
    {
        _health.Died -= OnDied;
    }

    private void OnDied()
    {
        if (_isDead)
            return;

        _isDead = true;

        if (_collider != null)
            _collider.enabled = false;

        if (_targetSelector != null)
            _targetSelector.enabled = false;

        if (_targetRotator != null)
            _targetRotator.enabled = false;

        _robot.StateMachine.SwitchTo<DeadState>();
        _container.Remove(_robot);
        _animator.DieTrigger();
        _coinsStorage.Add(_robot.Data.GetSellingPrice());
    }

    private void Died()
    {
        gameObject.SetActive(false);
    }
}