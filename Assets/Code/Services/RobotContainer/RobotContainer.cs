using System;
using System.Collections.Generic;

public class RobotContainer : IRobotContainer
{
    private const int AddCount = 1;
    private const int RemoveCount = -1;

    private readonly List<IRobot> _robots;

    public event Action LeftContainerEmpty;
    public event Action RightContainerEmpty;

    public IReadOnlyList<IRobot> Robots => _robots;

    private int _leftCount;
    private int _rightCount;

    public RobotContainer()
    {
        _robots = new List<IRobot>(10);
    }

    public void Add(IRobot robot)
    {
        _robots.Add(robot);
        ChangeCount(robot.Side, AddCount);
    }

    public void Remove(IRobot robot)
    {
        _robots.Remove(robot);
        ChangeCount(robot.Side, RemoveCount);
    }

    public void SwitchState<T>() where T : IRobotBehaviourState
    {
        foreach (var robot in _robots)
            robot.StateMachine.SwitchTo<T>();
    }

    private void ChangeCount(RobotSide side, int changeValue)
    {
        if (side == RobotSide.Left)
            _leftCount += changeValue;
        else
            _rightCount += changeValue;

        CheckIsEmpty();
    }

    private void CheckIsEmpty()
    {
        if (_leftCount <= 0)
        {
            LeftContainerEmpty?.Invoke();
            return;
        }

        if (_rightCount <= 0)
        {
            RightContainerEmpty?.Invoke();
            return;
        }
    }
}