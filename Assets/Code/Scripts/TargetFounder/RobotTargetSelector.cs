using System;
using System.Collections.Generic;
using UnityEngine;

public class RobotTargetSelector : MonoBehaviour
{
    private const float ScanInterval = 0.2f;
    private const float TargetSwitchAdvantage = 0.8f;

    private IRobotContainer _container;
    private IRobot _owner;
    private Transform _ownerTransform;
    private IRobot _currentTarget;
    private float _scanTimer;

    public IRobot CurrentTarget => _currentTarget;
    //public event Action<IRobot> TargetChanged;

    public void Init(IRobot owner, IRobotContainer container)
    {
        _owner = owner;
        _container = container;
        _ownerTransform = owner?.Mover?.Transform;
        _scanTimer = ScanInterval;
    }

    private void Update()
    {
        if (_owner == null || _container == null || _ownerTransform == null)
            return;

        _scanTimer += Time.deltaTime;

        if (_scanTimer < ScanInterval)
            return;

        _scanTimer = 0f;
        Scan();
    }

    private void Scan()
    {
        IRobot nearest = FindNearest();

        if (nearest == _currentTarget)
            return;

        if (IsValid(_currentTarget) && nearest != null)
        {
            float currentDistance = GetSqrDistance(_currentTarget);
            float nearestDistance = GetSqrDistance(nearest);

            if (nearestDistance >= currentDistance * TargetSwitchAdvantage)
                return;
        }

        SetTarget(nearest);
    }

    private IRobot FindNearest()
    {
        IReadOnlyList<IRobot> robots = _container.Robots;
        IRobot nearest = null;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < robots.Count; i++)
        {
            IRobot robot = robots[i];

            if (IsValid(robot) == false)
                continue;

            float distance = GetSqrDistance(robot);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = robot;
            }
        }

        return nearest;
    }

    private bool IsValid(IRobot robot)
    {
        if (robot == null || ReferenceEquals(robot, _owner))
            return false;

        if (robot is UnityEngine.Object unityObject && unityObject == null)
            return false;

        if (robot.Side == _owner.Side)
            return false;

        if (IsInContainer(robot) == false)
            return false;

        Transform targetTransform = robot.Mover?.Transform;

        return targetTransform != null && targetTransform.gameObject.activeInHierarchy;
    }

    private bool IsInContainer(IRobot robot)
    {
        IReadOnlyList<IRobot> robots = _container.Robots;

        for (int i = 0; i < robots.Count; i++)
        {
            if (ReferenceEquals(robots[i], robot))
                return true;
        }

        return false;
    }

    private float GetSqrDistance(IRobot robot)
    {
        Transform targetTransform = robot.Mover.Transform;
        return (_ownerTransform.position - targetTransform.position).sqrMagnitude;
    }

    private void SetTarget(IRobot target)
    {
        _currentTarget = target;

        Transform targetTransform = target?.Mover?.Transform;
        _owner.Mover.SetTarget(targetTransform);
        //TargetChanged?.Invoke(target);
    }
}
