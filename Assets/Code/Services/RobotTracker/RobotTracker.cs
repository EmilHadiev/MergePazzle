using System;
using Zenject;

public class RobotTracker : IRobotTracker, IInitializable, IDisposable
{
    private readonly IRobotContainer _container;
    private readonly ICombatSystem _combatSystem;

    public event Action LeftWon;
    public event Action RightWon;

    public RobotTracker(IRobotContainer container, ICombatSystem combatSystem)
    {
        _container = container;
        _combatSystem = combatSystem;
    }

    public void Initialize()
    {
        _container.LeftContainerEmpty += StopCombat;
        _container.RightContainerEmpty += StopCombat;
    }

    public void Dispose()
    {
        _container.LeftContainerEmpty -= StopCombat;
        _container.RightContainerEmpty -= StopCombat;
    }

    private void StopCombat()
    {
        _combatSystem.StopCombat();
    }
}
