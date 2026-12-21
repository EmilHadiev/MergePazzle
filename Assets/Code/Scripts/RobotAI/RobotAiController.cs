using UnityEngine;
using Zenject;

public class RobotAiController : IInitializable
{
    private readonly AiDifficultyConfig _config;
    private readonly IAiBudget _budget;

    public RobotAiController(AiDifficultyConfig config, IAiBudget budget)
    {
        _config = config;
        _budget = budget;
    }

    public void Initialize()
    {
        Debug.Log($"[AI] Difficulty: {_config.Difficulty}, budget: {_budget.Money}/{_budget.MaxBudget}");
    }
}