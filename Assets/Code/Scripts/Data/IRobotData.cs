using UnityEngine;

public interface IRobotData
{
    float AttackRadius { get; }
    float AttackRange { get; }
    LayerMask AttackTarget { get; }
    AttackType AttackType { get; }
    float MoveSpeed { get; }
    RobotsName RobotName { get; }
    float StartAttackSpeed { get; }
    float StartDamage { get; }
    float StartHealth { get; }
    int StartPrice { get; }
    float StartPoise { get; }
    float PoisePerSecond { get; }
    int RobotLevel { get; }
    int TotalSpent { get; }
    Sprite Sprite { get; }

    public void LevelUp(int paidPrice);
    public float GetTotalHealth();
    public float GetTotalDamage();
    public int GetSellingPrice();
    public float GetUpgradePrice();
    public float GetTotalStability();
    public string GetName(string langCode);
}