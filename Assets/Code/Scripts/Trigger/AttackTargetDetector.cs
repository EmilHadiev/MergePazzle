using System;
using System.Collections.Generic;
using UnityEngine;

public class AttackTargetDetector : MonoBehaviour
{
    private static readonly Predicate<Collider> IsDestroyed = collider => collider == null;

    [SerializeField] private AttackSensor _sensor;

    private readonly List<Collider> _targets = new();

    private IRobotBehaviourStateMachine _stateMachine;
    private IRobot _robot;

    private void OnValidate()
    {
        _sensor ??= GetComponentInChildren<AttackSensor>();
    }

    private void Start()
    {
        _robot = GetComponent<IRobot>();
        _stateMachine = _robot.StateMachine;
    }

    private void OnEnable()
    {
        _sensor.TargetDetected += TargetFounded;
        _sensor.TargetLost += TargetLost;
    }

    private void OnDisable()
    {
        _sensor.TargetDetected -= TargetFounded;
        _sensor.TargetLost -= TargetLost;
        _targets.Clear();
    }

    private void TargetFounded(Collider collider)
    {
        if (IsEnemy(collider) == false || _targets.Contains(collider))
            return;

        _targets.RemoveAll(IsDestroyed);

        bool isFirstTarget = _targets.Count == 0;
        _targets.Add(collider);

        if (isFirstTarget && _stateMachine.CurrentState is RobotMoveState)
            _stateMachine.SwitchTo<RobotAttackState>();
    }

    private void TargetLost(Collider collider)
    {
        if (_targets.Remove(collider) == false)
            return;

        _targets.RemoveAll(IsDestroyed);

        if (_targets.Count == 0 && _stateMachine.CurrentState is RobotAttackState)
            _stateMachine.SwitchTo<RobotMoveState>();
    }

    private bool IsEnemy(Collider collider)
    {
        IRobot otherRobot = collider.GetComponentInParent<IRobot>();

        if (otherRobot == null || _robot == null)
            return false;

        if (otherRobot == _robot || otherRobot.Side == _robot.Side)
            return false;

        IHealth health = collider.GetComponentInParent<IHealth>();
        return health == null || health.IsDead == false;
    }
}
