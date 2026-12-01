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
    float StartPrice { get; }
    float StartPoise { get; }
    float PoisePerSecond { get; }
    int RobotLevel { get; }
    Sprite Sprite { get; }

    public void LevelUp();
    public float GetTotalHealth();
    public float GetTotalDamage();
    public float GetSellingPrice();
    public float GetUpgradePrice();
    public float GetTotalStability();
}