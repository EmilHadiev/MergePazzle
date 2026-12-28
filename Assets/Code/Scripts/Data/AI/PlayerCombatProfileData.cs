using System;
using UnityEngine;

[Serializable]
public class PlayerCombatProfileData
{
    [SerializeField] private int _meleeCount;
    [SerializeField] private int _rangedCount;
    [SerializeField] private float _totalHealth;
    [SerializeField] private float _totalDps;
    [SerializeField] private int _upgradeCount;
    [SerializeField] private int _maxRobotLevel;

    public int MeleeCount => _meleeCount;
    public int RangedCount => _rangedCount;
    public int RobotCount => _meleeCount + _rangedCount;

    public float TotalHealth => _totalHealth;
    public float TotalDps => _totalDps;
    public float CombatPower => _totalHealth + _totalDps;

    public int UpgradeCount => _upgradeCount;
    public int MaxRobotLevel => _maxRobotLevel;

    public void Add(IRobot robot)
    {
        if (robot == null || robot.Data == null)
            return;

        IRobotData data = robot.Data;

        if (data.AttackType == AttackType.Melee)
            _meleeCount++;
        else
            _rangedCount++;

        _totalHealth += data.GetTotalHealth();
        _totalDps += data.GetTotalDamage() * data.StartAttackSpeed;
        _upgradeCount += Mathf.Max(0, data.RobotLevel - 1);
        _maxRobotLevel = Mathf.Max(_maxRobotLevel, data.RobotLevel);
    }

    public override string ToString()
    {
        return $"robots={RobotCount} (melee={MeleeCount}, ranged={RangedCount}), " +
               $"health={TotalHealth:0.#}, dps={TotalDps:0.#}, " +
               $"upgrades={UpgradeCount}, maxLevel={MaxRobotLevel}";
    }
}