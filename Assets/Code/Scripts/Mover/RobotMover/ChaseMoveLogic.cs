using UnityEngine;

public class ChaseMoveLogic : IMovable
{
    private const float TurnSpeed = 720f;
    private const float MinDirectionSqrMagnitude = 0.0001f;

    private readonly Transform _robot;
    private readonly IRobotData _data;
    private readonly ICharacterAnimator _animator;

    private Transform _target;
    private bool _isWorking;
    private bool _isMoving;

    public ChaseMoveLogic(Transform robot, IRobotData data, ICharacterAnimator animator, Transform target = null)
    {
        _robot = robot;
        _data = data;
        _animator = animator;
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
            MoveForward();
            return;
        }

        Vector3 direction = _target.position - _robot.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < MinDirectionSqrMagnitude)
        {
            SetMoving(false);
            return;
        }

        Rotate(direction);

        if (direction.magnitude <= _data.AttackRange)
        {
            SetMoving(false);
            return;
        }

        MoveForward();
    }

    private void MoveForward()
    {
        _robot.Translate(_robot.forward * GetSpeed() * Time.deltaTime, Space.World);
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
