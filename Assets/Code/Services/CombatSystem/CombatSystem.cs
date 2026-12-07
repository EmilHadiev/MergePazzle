using System;

public class CombatSystem : ICombatSystem
{
    public event Action CombatStarted;
    public event Action CombatEnded;

    public void StartCombat() => CombatStarted?.Invoke();

    public void StopCombat() => CombatEnded?.Invoke();
}