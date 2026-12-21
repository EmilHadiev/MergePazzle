using System;

public class AiBudget : IAiBudget
{
    private readonly AiDifficultyConfig _config;

    public int MaxBudget { get; private set; }
    public int Money { get; private set; }

    public AiBudget(AiDifficultyConfig config)
    {
        if (config == null)
            throw new ArgumentNullException(nameof(config));

        _config = config;
        MaxBudget = Math.Max(config.StartBudget, config.MaxBudget);
        Money = Math.Min(config.StartBudget, MaxBudget);
    }

    public void AddBattleIncome()
    {
        Add(_config.IncomePerBattle);
    }

    public void Add(int value)
    {
        CheckCorrectValue(value);
        Money = Math.Min(MaxBudget, Money + value);
    }

    private void CheckCorrectValue(int value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value));
    }

    public bool TrySpend(int value)
    {
        CheckCorrectValue(value);

        if (Money < value)
            return false;

        Money -= value;
        return true;
    }
}