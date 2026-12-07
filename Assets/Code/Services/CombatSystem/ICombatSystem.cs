using System;

public interface ICombatSystem
{
    void StartCombat();
    void StopCombat();

    public event Action CombatStarted;
    public event Action CombatEnded;
}