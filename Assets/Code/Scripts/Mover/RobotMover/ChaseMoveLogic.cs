using System.Collections.Generic;
using UnityEngine;

public class ChaseMoveLogic : IMovable
{
    private const float TurnSpeed = 720f;
    private const float MinDirectionSqrMagnitude = 0.0001f;
    private const float MinSeparationSqrMagnitude = 0.000001f;
    private const float SeparationPadding = 0.05f;
    private const float SeparationWeight = 2f;
    private const float AvoidanceWeight = 1.25f;
    private const float LateralDeadZone = 0.05f;
    private const float DefaultBodyRadius = 0.5f;
    private const float MinDistance = 0.001f;

    private readonly Transform _robot;
    private readonly IRobot _owner;
    private readonly IRobotContainer _container;
    private readonly Collider _collider;
    private readonly IRobotData _data;
    private readonly ICharacterAnimator _animator;
    private readonly float _preferredAvoidanceSide;

    private Transform _target;
    private bool _isWorking;
    private bool _isMoving;

    public ChaseMoveLogic(Transform robot, IRobot owner, IRobotData data, ICharacterAnimator animator,
        IRobotContainer container, Transform target = null)
    {
        _robot = robot;
        _owner = owner;
        _data = data;
        _animator = animator;
        _container = container;
        _collider = robot != null ? robot.GetComponent<Collider>() : null;
        _preferredAvoidanceSide = robot != null && (robot.GetInstanceID() & 1) != 0 ? 1f : -1f;
        _target = target;
    }

    public void SetTarget(Transform target) => _target = target;

    public void ClearTarget() => _target = null;

    public void StartMove()
    {
        _isWorking = true;
        _isMoving = true;
        _animator.StartRunning();
    }

    public void StopMove()
    {
        _isWorking = false;
        _isMoving = false;
        _animator.StopRunning();
    }

    public void Update()
    {
        if (_isWorking == false)
            return;

        if (_target == null)
        {
            Move(_robot.forward);
            return;
        }

        Vector3 direction = _target.position - _robot.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < MinDirectionSqrMagnitude)
        {
            SetMoving(false);
            return;
        }

        Vector3 targetDirection = direction.normalized;
        Rotate(targetDirection);

        Vector3 avoidance = GetAvoidance(targetDirection, out Vector3 overlapPush);

        if (direction.magnitude <= _data.AttackRange)
        {
            if (overlapPush.sqrMagnitude > MinSeparationSqrMagnitude)
            {
                Move(overlapPush.normalized);
                ResolveOverlap();
            }
            else
            {
                SetMoving(false);
            }

            return;
        }

        Vector3 moveDirection = targetDirection + avoidance;

        if (moveDirection.sqrMagnitude < MinDirectionSqrMagnitude)
            moveDirection = GetFallbackDirection(targetDirection);

        Move(moveDirection);
        ResolveOverlap();
    }

    private Vector3 GetAvoidance(Vector3 targetDirection, out Vector3 overlapPush)
    {
        overlapPush = Vector3.zero;

        if (_owner == null || _container == null || _robot == null)
            return Vector3.zero;

        Vector3 tangent = Vector3.zero;
        Vector3 position = _robot.position;
        float ownRadius = GetBodyRadius(_robot);
        float moveStep = Mathf.Max(GetSpeed() * Time.deltaTime, MinDistance);
        Vector3 predictedPosition = position + targetDirection * moveStep;
        Vector3 right = Vector3.Cross(Vector3.up, targetDirection);

        if (right.sqrMagnitude < MinDirectionSqrMagnitude)
            right = _robot.right;

        right.y = 0f;
        right.Normalize();

        IReadOnlyList<IRobot> robots = _container.Robots;

        for (int i = 0; i < robots.Count; i++)
        {
            IRobot robot = robots[i];

            if (IsAlly(robot) == false)
                continue;

            Transform otherTransform = robot.Mover.Transform;
            Vector3 offset = position - otherTransform.position;
            offset.y = 0f;

            float minDistance = ownRadius + GetBodyRadius(otherTransform) + SeparationPadding;
            float distanceSqr = offset.sqrMagnitude;
            bool isOverlapping = distanceSqr < minDistance * minDistance;

            Vector3 predictedOffset = predictedPosition - otherTransform.position;
            predictedOffset.y = 0f;
            bool willCollide = predictedOffset.sqrMagnitude < minDistance * minDistance;

            if (isOverlapping == false && willCollide == false)
                continue;

            float distance = Mathf.Sqrt(distanceSqr);
            Vector3 awayDirection = distance > MinDistance
                ? offset / distance
                : right * _preferredAvoidanceSide;

            if (isOverlapping)
                overlapPush += awayDirection * (minDistance - distance);

            if (distance <= MinDistance)
                continue;

            Vector3 toAlly = -offset;
            float ahead = Vector3.Dot(toAlly, targetDirection);

            if (ahead <= 0f)
                continue;

            float lateral = Vector3.Dot(toAlly, right);
            float lateralFraction = Mathf.Abs(lateral) / distance;
            float side = lateralFraction > LateralDeadZone ? -Mathf.Sign(lateral) : _preferredAvoidanceSide;
            float frontFactor = Mathf.Clamp01(ahead / distance);
            float lateralFactor = 1f - Mathf.Clamp01(lateralFraction);

            tangent += right * (side * frontFactor * lateralFactor * AvoidanceWeight);
        }

        return tangent + overlapPush * SeparationWeight;
    }

    private Vector3 GetOverlapPush()
    {
        if (_owner == null || _container == null || _robot == null)
            return Vector3.zero;

        Vector3 push = Vector3.zero;
        Vector3 position = _robot.position;
        float ownRadius = GetBodyRadius(_robot);
        IReadOnlyList<IRobot> robots = _container.Robots;

        for (int i = 0; i < robots.Count; i++)
        {
            IRobot robot = robots[i];

            if (IsAlly(robot) == false)
                continue;

            Transform otherTransform = robot.Mover.Transform;
            Vector3 offset = position - otherTransform.position;
            offset.y = 0f;

            float minDistance = ownRadius + GetBodyRadius(otherTransform) + SeparationPadding;
            float distanceSqr = offset.sqrMagnitude;

            if (distanceSqr >= minDistance * minDistance)
                continue;

            float distance = Mathf.Sqrt(distanceSqr);
            Vector3 direction = distance > MinDistance
                ? offset / distance
                : new Vector3(_preferredAvoidanceSide, 0f, 0f);

            push += direction * (minDistance - distance);
        }

        return push;
    }

    private void ResolveOverlap()
    {
        Vector3 push = GetOverlapPush();

        if (push.sqrMagnitude <= MinSeparationSqrMagnitude)
            return;

        float maxStep = GetSpeed() * Time.deltaTime;
        Vector3 step = Vector3.ClampMagnitude(push, maxStep);
        _robot.Translate(step, Space.World);
    }

    private bool IsAlly(IRobot robot)
    {
        if (robot == null || ReferenceEquals(robot, _owner))
            return false;

        if (robot is Object unityObject && unityObject == null)
            return false;

        if (robot.Side != _owner.Side)
            return false;

        Transform otherTransform = robot.Mover?.Transform;
        return otherTransform != null
            && otherTransform != _robot
            && otherTransform.gameObject.activeInHierarchy;
    }

    private float GetBodyRadius(Transform robotTransform)
    {
        Collider collider = robotTransform == _robot
            ? _collider
            : robotTransform.GetComponent<Collider>();

        if (collider == null)
            return DefaultBodyRadius;

        Vector3 scale = robotTransform.lossyScale;
        float horizontalScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));

        if (collider is CapsuleCollider capsule)
            return capsule.radius * horizontalScale;

        if (collider is SphereCollider sphere)
            return sphere.radius * horizontalScale;

        Vector3 extents = collider.bounds.extents;
        return Mathf.Max(extents.x, extents.z);
    }

    private Vector3 GetFallbackDirection(Vector3 targetDirection)
    {
        Vector3 right = Vector3.Cross(Vector3.up, targetDirection);

        if (right.sqrMagnitude < MinDirectionSqrMagnitude)
            right = _robot.right;

        right.y = 0f;
        return right.normalized * _preferredAvoidanceSide;
    }

    private void Move(Vector3 direction)
    {
        if (direction.sqrMagnitude < MinDirectionSqrMagnitude)
        {
            SetMoving(false);
            return;
        }

        _robot.Translate(direction.normalized * GetSpeed() * Time.deltaTime, Space.World);
        SetMoving(true);
    }

    private void Rotate(Vector3 direction)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        _robot.rotation = Quaternion.RotateTowards(_robot.rotation, targetRotation, TurnSpeed * Time.deltaTime);
    }

    private void SetMoving(bool value)
    {
        if (_isMoving == value)
            return;

        _isMoving = value;

        if (_isMoving)
            _animator.StartRunning();
        else
            _animator.StopRunning();
    }

    private float GetSpeed() => _data.MoveSpeed;
}
