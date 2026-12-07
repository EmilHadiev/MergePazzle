using System;

public interface IRobotTracker
{
    public event Action LeftWon;
    public event Action RightWon;
}