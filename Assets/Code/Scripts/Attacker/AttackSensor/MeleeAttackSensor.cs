using System;
using UnityEngine;

[RequireComponent(typeof(TriggerObserver))]
[RequireComponent(typeof(MeleeTargetObserver))]
public class MeleeAttackSensor : AttackSensor
{
    [SerializeField] private TriggerObserver _observer;
    [SerializeField] private MeleeTargetObserver _targetObserver;

    private IRobot _owner;

    public override event Action<Collider> TargetDetected;
    public override event Action<Collider> TargetLost;

    private void OnValidate()
    {
        _observer ??= GetComponent<TriggerObserver>();
        _targetObserver ??= GetComponent<MeleeTargetObserver>();
    }

    private void OnEnable()
    {
        _observer.Entered += OnTargetDetected;
        _observer.Exited += OnTargetLost;
    }

    private void OnDisable()
    {
        _observer.Entered -= OnTargetDetected;
        _observer.Exited -= OnTargetLost;
    }

    private void Start()
    {
        var data = GetComponentInParent<IRobot>().Data;
        SetZoneOptions(_observer.GetComponent<SphereCollider>(), data.AttackRadius);
        SetZonePosition(data.AttackRange);
        _targetObserver.Init(OnTargetLost);
    }

    protected override void OnTargetDetected(Collider target)
    {
        if (IsFriendly(target) || IsDead(target))
            return;

        TargetDetected?.Invoke(target);
    }

    protected override void OnTargetLost(Collider target)
    {
        if (IsFriendly(target))
            return;

        TargetLost?.Invoke(target);
    }

    private bool IsDead(Collider other)
    {
        IHealth health = other.GetComponentInParent<IHealth>();
        return health != null && health.IsDead;
    }

    private bool IsFriendly(Collider other)
    {
        if (_owner == null)
            _owner = GetComponentInParent<IRobot>();

        if (_owner == null)
            return false;

        IRobot otherRobot = other.GetComponentInParent<IRobot>();
        return otherRobot != null && (otherRobot == _owner || otherRobot.Side == _owner.Side);
    }

    private void SetZoneOptions(SphereCollider collider, float attackRadius)
    {
        collider.radius = attackRadius;
        collider.isTrigger = true;
    }

    private void SetZonePosition(float attackRange)
    {
        Vector3 newPos = transform.localPosition;
        newPos.z = attackRange;
        transform.localPosition = newPos;
    }
}