using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(RobotMover))]
[RequireComponent(typeof(CharacterAnimator))]
[RequireComponent(typeof(RobotAttackPerformer))]
[RequireComponent(typeof(RobotHealth))]
[RequireComponent(typeof(RobotSoundObserver))]
[RequireComponent(typeof(RobotTargetRotator))]
[RequireComponent(typeof(RobotUpgrader))]
[RequireComponent(typeof(RobotDeleter))]
[RequireComponent(typeof(RobotLifter))]
[RequireComponent(typeof(RobotStability))]
[RequireComponent(typeof(RobotTargetSelector))]
public class Robot : MonoBehaviour, IRobot
{
    [SerializeField] private CharacterAnimator _animator;
    [SerializeField] private RobotMover _mover;
    [SerializeField] private RobotAttackPerformer _attacker;
    [SerializeField] private RobotsName _robotName;
    [SerializeField] private RobotUpgrader _upgrader;
    [SerializeField] private RobotDeleter _deleter;
    [SerializeField] private RobotStability _stability;
    [SerializeField] private RobotTargetSelector _selector;

    private RobotData _data;

    public ICharacterAnimator Animator => _animator;
    public IMover Mover => _mover;
    public IRobotData Data => _data;
    public IRobotBehaviourStateMachine StateMachine { get; private set; }

    public IRobotUpgrader Upgrader => _upgrader;
    public IRobotDeleter Deleter => _deleter;

    public RobotsName Name => _robotName;
    public RobotSide Side { get; private set; }
    public IRobotStability Stability => _stability;

    private void OnValidate()
    {
        _animator ??= GetComponent<CharacterAnimator>();
        _attacker ??= GetComponent<RobotAttackPerformer>();
        _mover ??= GetComponent<RobotMover>();
        _upgrader ??= GetComponent<RobotUpgrader>();
        _deleter ??= GetComponent<RobotDeleter>();
        _stability ??= GetComponent<RobotStability>();
        _selector ??= GetComponent<RobotTargetSelector>();
    }

    private void Awake()
    {
        var viewer = GetComponentInChildren<RobotDeleterAndUpgraderView>();
        var sensor = GetComponentInChildren<AttackSensor>();
        StateMachine = new RobotBehaviourStateMachine(_attacker, _mover, viewer, sensor);
    }

    private void Start()
    {
        StateMachine.SwitchTo<IdleState>();
    }

    [Inject]
    public void Construct(IEnumerable<RobotData> data, IRobotContainer container)
    {
        var tmpData = data.First(n => n.RobotName == _robotName);
        _data = Instantiate(tmpData);

        _mover.Init(container);
        _selector.Init(this, container);
    }

    public void SetSide(RobotSide side)
    {
        Side = side;
    }
}