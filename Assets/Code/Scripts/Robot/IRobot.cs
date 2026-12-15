public interface IRobot
{
    ICharacterAnimator Animator { get; }
    IMover Mover { get; }
    IRobotBehaviourStateMachine StateMachine { get; }
    IRobotData Data { get; }
    IRobotUpgrader Upgrader { get; }
    IRobotDeleter Deleter { get; }
    RobotSide Side { get; }
    IRobotStability Stability { get; }
}