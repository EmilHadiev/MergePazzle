using UnityEngine;

public class RobotMover : MonoBehaviour, IMover
{
    private IMovable _movable;
    private ChaseMoveLogic _chaseLogic;
    private Transform _target;

    public Transform Transform => transform;

    private void Start()
    {
        IRobot robot = GetComponent<IRobot>();
        var data = robot.Data;
        var animator = robot.Animator;

        _chaseLogic = new ChaseMoveLogic(transform, data, animator, _target);
        _movable = _chaseLogic;
        StopMoving();
    }

    private void Update()
    {
        _movable?.Update();
    }

    public void SetTarget(Transform target)
    {
        _target = target;
        _chaseLogic?.SetTarget(target);
    }

    public void StartMoving()
    {
        _movable?.StartMove();
    }

    public void StopMoving()
    {
        _movable?.StopMove();
    }

    public void SetLogic()
    {

    }
}