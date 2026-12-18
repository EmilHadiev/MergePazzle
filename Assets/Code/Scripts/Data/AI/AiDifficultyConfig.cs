using UnityEngine;

[CreateAssetMenu(menuName = "Data/Ai/" + nameof(AiDifficultyConfig), fileName = nameof(AiDifficultyConfig))]
public class AiDifficultyConfig : ScriptableObject
{
    [Header("Сложность")]
    [Tooltip("Уровень сложности")]
    [SerializeField] private AiDifficulty difficulty = AiDifficulty.Easy;

    [Header("Экономика AI")]
    [Tooltip("Стартовые монеты AI")]
    [SerializeField, Min(0)] private int _startBudget = 100;
    [Tooltip("Доход после каждого боя")]
    [SerializeField, Min(0)] private int _incomePerBattle = 50;
    [Tooltip("Максимальный запас монет AI")]
    [SerializeField, Min(0)] private int _maxBudget = 300;

    public AiDifficulty Difficulty => difficulty;
    public int StartBudget => _startBudget;
    public int IncomePerBattle => _incomePerBattle;
    public int MaxBudget => _maxBudget;

    private void OnValidate()
    {
        _startBudget = Mathf.Max(0, _startBudget);
        _incomePerBattle = Mathf.Max(0, _incomePerBattle);
        _maxBudget = Mathf.Max(_startBudget, _maxBudget);
    }
}