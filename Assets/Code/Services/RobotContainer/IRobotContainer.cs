using System;

public interface IRobotContainer
{
    public event Action LeftContainerEmpty;
    public event Action RightContainerEmpty;

    public void Add(IRobot robot);
    public void Remove(IRobot robot);

    public void SwitchState<T>() where T : IRobotBehaviourState;
}