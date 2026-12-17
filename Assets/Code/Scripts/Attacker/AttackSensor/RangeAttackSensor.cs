using System;
using UnityEngine;

public class RangeAttackSensor : AttackSensor
{
    private const int MaxTargets = 16;

    private IRobot _owner;
    private IRobotData _data;
    private RaycastHit[] _hits;
    private Collider _currentTarget;

    private bool _isTargetFound;
    private float _time;

    public override event Action<Collider> TargetDetected;
    public override event Action<Collider> TargetLost;

    private void Start()
    {
        _owner = GetComponentInParent<IRobot>();
        _data = _owner.Data;
        _hits = new RaycastHit[MaxTargets];
    }

    private void Update()
    {
        if (_time > Time.deltaTime)
        {
            _time = 0;
            SearchTarget();
        }
        else
        {
            _time += Time.deltaTime;
        }
    }

    private void SearchTarget()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        int count = Physics.RaycastNonAlloc(ray, _hits, _data.AttackRange, _data.AttackTarget);

        Collider nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider hit = _hits[i].collider;

            if (hit == null || IsAlly(hit))
                continue;

            if (_hits[i].distance < nearestDistance)
            {
                nearestDistance = _hits[i].distance;
                nearestEnemy = hit;
            }
        }

        if (nearestEnemy == null)
        {
            OnTargetLost(_currentTarget);
            return;
        }

        if (_currentTarget == nearestEnemy && _isTargetFound)
            return;

        OnTargetLost(_currentTarget);
        _currentTarget = nearestEnemy;
        OnTargetDetected(_currentTarget);
    }

    private bool IsAlly(Collider collider)
    {
        if (_owner == null)
            return false;

        IRobot robot = collider.GetComponentInParent<IRobot>();

        if (robot != null && (_owner == null || robot == _owner || robot.Side == _owner.Side))
            return true;

        IHealth health = collider.GetComponentInParent<IHealth>();
        return health != null && health.IsDead;
    }

    protected override void OnTargetDetected(Collider target)
    {
        if (_isTargetFound)
            return;

        _isTargetFound = true;
        TargetDetected?.Invoke(target);
    }

    protected override void OnTargetLost(Collider target)
    {
        if (_isTargetFound == false)
            return;

        _isTargetFound = false;
        TargetLost?.Invoke(target);
        _currentTarget = null;
        Array.Clear(_hits, 0, _hits.Length);
    }

    private void OnDrawGizmos()
    {
        if (_isTargetFound == false)
            return;

        Vector3 start = transform.position;
        Vector3 direction = transform.forward;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(start, start + direction * _data.AttackRange);
    }
}