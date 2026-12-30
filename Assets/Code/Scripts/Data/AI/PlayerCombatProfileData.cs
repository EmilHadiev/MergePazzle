using System;
using System.Collections.Generic;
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

    public PlayerCombatProfileData Clone()
    {
        return new PlayerCombatProfileData
        {
            _meleeCount = _meleeCount,
            _rangedCount = _rangedCount,
            _totalHealth = _totalHealth,
            _totalDps = _totalDps,
            _upgradeCount = _upgradeCount,
            _maxRobotLevel = _maxRobotLevel
        };
    }

    public static PlayerCombatProfileData Average(
        IReadOnlyList<PlayerCombatProfileData> snapshots)
    {
        if (snapshots == null)
            return new PlayerCombatProfileData();

        float meleeSum = 0f;
        float rangedSum = 0f;
        float healthSum = 0f;
        float dpsSum = 0f;
        float upgradeSum = 0f;
        float maxLevelSum = 0f;
        int count = 0;

        for (int i = 0; i < snapshots.Count; i++)
        {
            PlayerCombatProfileData snapshot = snapshots[i];

            if (snapshot == null)
                continue;

            meleeSum += snapshot._meleeCount;
            rangedSum += snapshot._rangedCount;
            healthSum += snapshot._totalHealth;
            dpsSum += snapshot._totalDps;
            upgradeSum += snapshot._upgradeCount;
            maxLevelSum += snapshot._maxRobotLevel;
            count++;
        }

        if (count == 0)
            return new PlayerCombatProfileData();

        return new PlayerCombatProfileData
        {
            _meleeCount = RoundAverage(meleeSum, count),
            _rangedCount = RoundAverage(rangedSum, count),
            _totalHealth = healthSum / count,
            _totalDps = dpsSum / count,
            _upgradeCount = RoundAverage(upgradeSum, count),
            _maxRobotLevel = RoundAverage(maxLevelSum, count)
        };
    }

    private static int RoundAverage(float sum, int count)
    {
        return Mathf.FloorToInt(sum / count + 0.5f);
    }

    public override string ToString()
    {
        return $"robots={RobotCount} (melee={MeleeCount}, ranged={RangedCount}), " +
               $"health={TotalHealth:0.#}, dps={TotalDps:0.#}, " +
               $"upgrades={UpgradeCount}, maxLevel={MaxRobotLevel}";
    }
}
