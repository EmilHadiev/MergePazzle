public interface IRobotBehaviourStateMachine
{
    IRobotBehaviourState CurrentState { get; }

    void SwitchTo<T>() where T : IRobotBehaviourState;
    void SwitchToPreviouesState();
}