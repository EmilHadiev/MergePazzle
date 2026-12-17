public class StubState : IRobotBehaviourState
{
    public void Enter()
    {

    }

    public void Exit()
    {

    }
}

public class DeadState : IRobotBehaviourState
{
    private readonly IAttackPerformer _attacker;
    private readonly IMover _mover;
    private readonly AttackSensor _attackSensor;

    public DeadState(IAttackPerformer attacker, IMover mover, AttackSensor attackSensor)
    {
        _attacker = attacker;
        _mover = mover;
        _attackSensor = attackSensor;
    }

    public void Enter()
    {
        _attacker.StopAttacking();
        _mover.StopMoving();
        _attackSensor.enabled = false;
    }

    public void Exit()
    {
    }
}