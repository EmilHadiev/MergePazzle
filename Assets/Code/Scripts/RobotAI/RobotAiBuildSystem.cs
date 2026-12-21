using System;
using UnityEngine;
using Zenject;

public class RobotAiBuildSystem : IInitializable, IDisposable
{
    private readonly AiDifficultyConfig _config;
    private readonly IAiBudget _budget;
    private readonly ICombatSystem _combatSystem;

    private bool _hasActiveCombat;

    public RobotAiBuildSystem(AiDifficultyConfig config, IAiBudget budget, ICombatSystem combat)
    {
        _config = config;
        _budget = budget;
        _combatSystem = combat;
    }

    public void Initialize()
    {
        Debug.Log($"[AI] Difficulty: {_config.Difficulty}, budget: {_budget.Money}/{_budget.MaxBudget}");
        _combatSystem.CombatStarted += OnCombatStarted;
        _combatSystem.CombatEnded += OnCombatEnded;
    }

    public void Dispose()
    {
        _combatSystem.CombatStarted -= OnCombatStarted;
        _combatSystem.CombatEnded -= OnCombatEnded;
    }

    private void OnCombatStarted()
    {
        _hasActiveCombat = true;
    }

    private void OnCombatEnded()
    {
        if (_hasActiveCombat == false)
            return;

        _hasActiveCombat = false;
        _budget.AddBattleIncome();
        Debug.Log($"[AI] Battle ended. Budget: {_budget.Money}/{_budget.MaxBudget}");
    }
}