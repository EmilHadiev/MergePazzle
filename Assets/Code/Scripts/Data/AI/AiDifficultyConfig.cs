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

    [Header("Состав Easy AI")]
    [Tooltip("Минимальное количество ближних роботов")]
    [SerializeField, Min(0)] private int _minMelee = 2;
    [Tooltip("Минимальное количество дальних роботов")]
    [SerializeField, Min(0)] private int _minRanged = 2;

    [Header("Выбор роботов")]
    [Tooltip("Сколько лучших по эффективности роботов участвует в случайном выборе")]
    [SerializeField, Range(1, 5)] private int _choicePoolSize = 2;

    [Header("Лимиты Easy AI")]
    [Tooltip("Максимальное количество роботов AI на поле")]
    [SerializeField, Min(1)] private int _maxRobots = 6;
    [Tooltip("Максимум одинаковых роботов одного типа")]
    [SerializeField, Min(1)] private int _maxCopiesPerRobot = 2;

    [Header("Адаптация Medium AI")]
    [Tooltip("На сколько Medium AI увеличивает минимум контр-роботов при перевесе игрока")]
    [SerializeField, Range(0, 2)] private int _mediumCounterBonus = 1;

    [Header("Адаптация Hard AI")]
    [Tooltip("На сколько Hard AI увеличивает минимум контр-роботов при перевесе игрока")]
    [SerializeField, Range(0, 2)] private int _hardCounterBonus = 2;

    [Tooltip("Множитель выгодности апгрейда Hard AI относительно покупки нового робота")]
    [SerializeField, Range(1f, 2f)] private float _hardUpgradePriority = 1.2f;

    public int MaxRobots => _maxRobots;
    public int MaxCopiesPerRobot => _maxCopiesPerRobot;

    public int MinMelee => _minMelee;
    public int MinRanged => _minRanged;
    public int ChoicePoolSize => _choicePoolSize;

    public int MediumCounterBonus => _mediumCounterBonus;

    public int HardCounterBonus => _hardCounterBonus;
    public float HardUpgradePriority => _hardUpgradePriority;

    public AiDifficulty Difficulty => difficulty;
    public int StartBudget => _startBudget;

    public void SetDifficulty(AiDifficulty value)
    {
        difficulty = value;
    }
    public int IncomePerBattle => _incomePerBattle;
    public int MaxBudget => _maxBudget;

    private void OnValidate()
    {
        _startBudget = Mathf.Max(0, _startBudget);
        _incomePerBattle = Mathf.Max(0, _incomePerBattle);
        _maxBudget = Mathf.Max(_startBudget, _maxBudget);
        _minMelee = Mathf.Max(0, _minMelee);
        _minRanged = Mathf.Max(0, _minRanged);
        _choicePoolSize = Mathf.Clamp(_choicePoolSize, 1, 5);
        _maxRobots = Mathf.Max(1, _maxRobots);
        _maxCopiesPerRobot = Mathf.Max(1, _maxCopiesPerRobot);
        _mediumCounterBonus = Mathf.Clamp(_mediumCounterBonus, 0, 2);
        _hardCounterBonus = Mathf.Clamp(_hardCounterBonus, 0, 2);
        _hardUpgradePriority = Mathf.Clamp(_hardUpgradePriority, 1f, 2f);
    }
}