public interface IAiBudget
{
    int MaxBudget { get; }
    int Money { get; }

    void Add(int value);
    void AddBattleIncome();
    bool TrySpend(int value);
}