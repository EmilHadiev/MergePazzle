using UnityEngine;

[CreateAssetMenu(menuName = "Data/" + nameof(RobotData), fileName = nameof(RobotData))]
public class RobotData : ScriptableObject, IRobotData
{
    private const float StabilityPerHealth = 0.2f;
    private const float RegenPerStability = 0.04f;
    private const float HighHealthThreshold = 40f;
    private const float HighHealthPenaltyPerPoint = 0.003f;

    [field: SerializeField] public float StartHealth { get; private set; }
    [field: SerializeField] public float StartDamage { get; private set; }
    [field: SerializeField] public float AttackRange { get; private set; } = 3f;
    [field: SerializeField] public float AttackRadius { get; private set; } = 3f;
    [field: SerializeField] public float StartAttackSpeed { get; private set; }
    [field: SerializeField] public float MoveSpeed { get; private set; }
    [field: SerializeField] public int StartPrice { get; private set; }
    [field: SerializeField] public AttackType AttackType { get; private set; }
    [field: SerializeField] public LayerMask AttackTarget { get; private set; }
    [field: SerializeField] public RobotsName RobotName { get; private set; }
    [field: SerializeField] public int RobotLevel { get; private set; } = 1;
    [field: SerializeField] public float StartPoise { get; private set; }
    [field: SerializeField] public float PoisePerSecond { get; private set; }
    [field: SerializeField] public Sprite Sprite { get; private set; }
    [SerializeField] private TranslateDescriptionContainer _translater;

    // Сколько монет реально потрачено на покупку и все апгрейды робота.
    public int TotalSpent { get; private set; }

    private RobotStatsCalculator _statsCalculator;

    private void Awake()
    {
        _statsCalculator = new RobotStatsCalculator(this);
        TotalSpent = StartPrice;
    }

    private void OnValidate()
    {
        float highHealthPenalty = 1f + Mathf.Max(0f, StartHealth - HighHealthThreshold) * HighHealthPenaltyPerPoint;
        StartPoise = TruncateToOneDecimal(StartHealth * StabilityPerHealth / highHealthPenalty);
        PoisePerSecond = TruncateToOneDecimal(StartPoise * RegenPerStability);
    }

    private static float TruncateToOneDecimal(float value)
    {
        return Mathf.Floor(value * 10f) / 10f;
    }

    public void LevelUp(int paidPrice)
    {
        TotalSpent += paidPrice;
        RobotLevel++;
    }

    public float GetTotalHealth() => _statsCalculator.GetHealth();
    public float GetTotalDamage() => _statsCalculator.GetDamage();
    public int GetSellingPrice() => _statsCalculator.GetSellingPrice();
    public float GetUpgradePrice() => _statsCalculator.GetTotalPrice();
    public float GetTotalStability() => _statsCalculator.GetTotalStability();

    public string GetName(string langCode)
    {
        return _translater.GetDescription(langCode);
    }
}