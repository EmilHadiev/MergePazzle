using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class RobotAiBuildSystem : IInitializable, IDisposable
{
    private const float StartLevelStatCoefficient = 0.5f;

    private readonly AiDifficultyConfig _config;
    private readonly IAiBudget _budget;
    private readonly ICombatSystem _combatSystem;
    private readonly IRobotFactory _factory;
    private readonly IRobotContainer _container;
    private readonly CellRegistry _cellRegistry;
    private readonly IEnumerable<RobotData> _catalog;
    private readonly PlayerCombatProfileService _playerProfile;

    private bool _isPlacing;
    private bool _hasPlacedInitialRobot;

    private bool _hasActiveCombat;

    public RobotAiBuildSystem(AiDifficultyConfig config, IAiBudget budget, ICombatSystem combat, 
        IRobotFactory factory, IRobotContainer container, 
        CellRegistry registry, PlayerCombatProfileService playerProfile, IEnumerable<RobotData> data)
    {
        _config = config;
        _budget = budget;
        _combatSystem = combat;
        _factory = factory;
        _container = container;
        _cellRegistry = registry;
        _catalog = data;
        _playerProfile = playerProfile;
    }

    public void Initialize()
    {
        Debug.Log($"[AI] Difficulty: {_config.Difficulty}, budget: {_budget.Money}/{_budget.MaxBudget}");
        _combatSystem.CombatStarted += OnCombatStarted;
        _combatSystem.CombatEnded += OnCombatEnded;
        _cellRegistry.Changed += OnCellsChanged;

        TryPlaceRobot(true);
    }

    public void Dispose()
    {
        _combatSystem.CombatStarted -= OnCombatStarted;
        _combatSystem.CombatEnded -= OnCombatEnded;
        _cellRegistry.Changed -= OnCellsChanged;
    }

    private void OnCellsChanged()
    {
        if (_hasPlacedInitialRobot)
            return;

        TryPlaceRobot(true);
    }

    private bool TryPlaceRobot(bool keepBuilding = false)
    {
        if (_isPlacing)
            return true;

        if (CountAiRobots() >= _config.MaxRobots)
            return false;

        AttackType? baseRequired = GetBaseRequiredAttackType();
        AttackType? requiredType = baseRequired ?? GetCounterRequiredAttackType();
        RobotData robot = GetBestRobot(requiredType, baseRequired.HasValue);

        if (robot == null)
            return false;

        Cell cell = GetBestCell(robot);

        if (cell == null)
            return false;

        if (_budget.TrySpend(robot.StartPrice) == false)
            return false;

        _isPlacing = true;
        PlaceRobotAsync(robot, cell, keepBuilding).Forget();
        return true;
    }

    private int CountAiRobots()
    {
        int count = 0;

        foreach (IRobot robot in _container.Robots)
        {
            if (robot == null || robot.Side != RobotSide.Right || robot.Data == null)
                continue;

            count++;
        }

        return count;
    }

    private int CountAiRobots(RobotsName robotName)
    {
        int count = 0;

        foreach (IRobot robot in _container.Robots)
        {
            if (robot == null || robot.Side != RobotSide.Right || robot.Data == null)
                continue;

            if (robot.Data.RobotName == robotName)
                count++;
        }

        return count;
    }

    private AttackType? GetBaseRequiredAttackType()
    {
        if (CountAiRobots(AttackType.Melee) < _config.MinMelee)
            return AttackType.Melee;

        if (CountAiRobots(AttackType.Range) < _config.MinRanged)
            return AttackType.Range;

        return null;
    }

    private AttackType? GetCounterRequiredAttackType()
    {
        if (CountAiRobots(AttackType.Melee) < GetTargetMin(AttackType.Melee))
            return AttackType.Melee;

        if (CountAiRobots(AttackType.Range) < GetTargetMin(AttackType.Range))
            return AttackType.Range;

        return null;
    }

    private int GetTargetMin(AttackType type)
    {
        int target = type == AttackType.Melee
        ? _config.MinMelee
        : _config.MinRanged;

        int counterBonus = GetCounterBonus();

        if (counterBonus == 0)
            return target;

        PlayerCombatProfileData profile = _playerProfile.Current;

        int advantage = type == AttackType.Melee
            ? profile.RangedCount - profile.MeleeCount
            : profile.MeleeCount - profile.RangedCount;

        if (advantage <= 0)
            return target;

        AttackType otherType = type == AttackType.Melee
            ? AttackType.Range
            : AttackType.Melee;

        int otherMin = otherType == AttackType.Melee
            ? _config.MinMelee
            : _config.MinRanged;

        int maxForType = Mathf.Max(target, _config.MaxRobots - otherMin);

        return Mathf.Min(target + counterBonus, maxForType);
    }

    private int GetCounterBonus()
    {
        return _config.Difficulty switch
        {
            AiDifficulty.Medium => _config.MediumCounterBonus,
            AiDifficulty.Hard => _config.HardCounterBonus,
            _ => 0
        };
    }


    private int CountAiRobots(AttackType attackType)
    {
        int count = 0;

        foreach (IRobot robot in _container.Robots)
        {
            if (robot == null || robot.Side != RobotSide.Right || robot.Data == null)
                continue;

            if (robot.Data.AttackType == attackType)
                count++;
        }

        return count;
    }

    private RobotData GetBestRobot(AttackType? requiredType, bool pickCheapest)
    {
        var candidates = new List<RobotData>();

        foreach (RobotData robot in _catalog)
        {
            if (robot == null || robot.StartPrice > _budget.Money)
                continue;

            if (requiredType.HasValue && robot.AttackType != requiredType.Value)
                continue;

            if (CountAiRobots(robot.RobotName) >= _config.MaxCopiesPerRobot)
                continue;

            candidates.Add(robot);
        }

        if (candidates.Count == 0)
            return null;

        if (requiredType.HasValue && pickCheapest)
        {
            int minPrice = int.MaxValue;

            foreach (RobotData robot in candidates)
            {
                if (robot.StartPrice < minPrice)
                    minPrice = robot.StartPrice;
            }

            RobotData bestCheapest = null;

            foreach (RobotData robot in candidates)
            {
                if (robot.StartPrice != minPrice)
                    continue;

                if (bestCheapest == null || GetEfficiency(robot) > GetEfficiency(bestCheapest))
                    bestCheapest = robot;
            }

            return bestCheapest;
        }

        candidates.Sort((a, b) => GetEfficiency(b).CompareTo(GetEfficiency(a)));

        if (_config.Difficulty == AiDifficulty.Hard)
            return candidates[0];

        int poolSize = Mathf.Min(_config.ChoicePoolSize, candidates.Count);
        return candidates[UnityEngine.Random.Range(0, poolSize)];
    }

    private float GetEfficiency(RobotData robot)
    {
        float health = robot.StartHealth * StartLevelStatCoefficient;

        float damagePerSecond =
            robot.StartDamage * StartLevelStatCoefficient * robot.StartAttackSpeed;

        return (health + damagePerSecond) / Mathf.Max(1, robot.StartPrice);
    }

    private Cell GetBestCell(RobotData robot)
    {
        Cell bestCell = null;
        bool preferFront = robot.AttackType == AttackType.Melee;

        foreach(Cell cell in _cellRegistry.Cells)
        {
            if (cell == null || cell.Side != RobotSide.Right)
                continue;

            if (cell.IsFree(robot.RobotName) == false)
                continue;

            if (bestCell == null)
            {
                bestCell = cell;
                continue;
            }

            float cellX = cell.transform.localPosition.x;
            float bestX = bestCell.transform.localPosition.x;

            if (preferFront ? cellX < bestX : cellX > bestX)
                bestCell = cell;
        }

        return bestCell;
    }

    private void OnCombatStarted()
    {
        _hasActiveCombat = true;
    }

    private void OnCombatEnded()
    {
        if (_hasActiveCombat == false)
            return;

        _hasActiveCombat = false;
        _budget.AddBattleIncome();
        Debug.Log($"[AI] Battle ended. Budget: {_budget.Money}/{_budget.MaxBudget}");
        if (_config.Difficulty != AiDifficulty.Easy)
        {
            Debug.Log(
                $"[AI] {_config.Difficulty} target composition: " +
                $"melee={GetTargetMin(AttackType.Melee)}, " +
                $"ranged={GetTargetMin(AttackType.Range)}. " +
                $"Player average: {_playerProfile.Current} " +
                $"(snapshots: {_playerProfile.SnapshotCount})");
        }
        ContinueBuildCycleAsync().Forget();
    }

    private async UniTaskVoid ContinueBuildCycleAsync()
    {
        await UniTask.Yield();

        while (TryUpgradeIfProfitable())
        {
        }

        if (TryPlaceRobot(true) == false)
        {
            while (TryUpgradeRobot())
            {
            }
        }
    }

    private float GetUpgradeEfficiency(IRobot robot, int price)
    {
        int level = Mathf.Max(1, robot.Data.RobotLevel);

        float healthGain = robot.Data.GetTotalHealth() / level;
        float damageGain = robot.Data.GetTotalDamage() / level;

        float gain = healthGain + damageGain * robot.Data.StartAttackSpeed;

        return gain / Mathf.Max(1, price);
    }

    private IRobot GetBestUpgrade(out int price, out float efficiency)
    {
        IRobot bestRobot = null;
        price = 0;
        efficiency = 0f;

        foreach (IRobot robot in _container.Robots)
        {
            if (robot == null || robot.Side != RobotSide.Right || robot.Data == null)
                continue;

            int upgradePrice = Convert.ToInt32(robot.Data.GetUpgradePrice());

            if (upgradePrice > _budget.Money)
                continue;

            float score = GetUpgradeEfficiency(robot, upgradePrice);

            if (bestRobot == null || score > efficiency)
            {
                bestRobot = robot;
                price = upgradePrice;
                efficiency = score;
            }
        }

        return bestRobot;
    }

    private float GetBestNewRobotEfficiency()
    {
        float best = 0f;

        foreach (RobotData robot in _catalog)
        {
            if (robot == null || robot.StartPrice > _budget.Money)
                continue;

            if (CountAiRobots(robot.RobotName) >= _config.MaxCopiesPerRobot)
                continue;

            float efficiency = GetEfficiency(robot);

            if (efficiency > best)
                best = efficiency;
        }

        return best;
    }

    private bool TryUpgradeIfProfitable()
    {
        if (GetBaseRequiredAttackType().HasValue)
            return false;

        IRobot robot = GetBestUpgrade(out int price, out float upgradeEfficiency);

        if (robot == null)
            return false;

        float newRobotEfficiency = GetBestNewRobotEfficiency();

        if (upgradeEfficiency * GetUpgradePriority() <= newRobotEfficiency)
            return false;

        return ExecuteUpgrade(robot, price);
    }

    private float GetUpgradePriority()
    {
        return _config.Difficulty == AiDifficulty.Hard
            ? _config.HardUpgradePriority
            : 1f;
    }

    private bool TryUpgradeRobot()
    {
        IRobot robot = GetBestUpgrade(out int price, out float _);

        if (robot == null)
            return false;

        return ExecuteUpgrade(robot, price);
    }

    private bool ExecuteUpgrade(IRobot robot, int price)
    {
        int moneyBefore = _budget.Money;
        robot.Upgrader.TryUpgrade();

        if (_budget.Money == moneyBefore)
            return false;

        Debug.Log(
            $"[AI] Upgraded {robot.Data.RobotName} to level {robot.Data.RobotLevel} " +
            $"for {price}. Budget: {_budget.Money}/{_budget.MaxBudget}");

        return true;
    }

    private async UniTaskVoid PlaceRobotAsync(RobotData robot, Cell cell, bool keepBuilding)
    {
        bool placed = true;

        try
        {
            Robot r = await _factory.CreateRobot(robot.RobotName);
            cell.TrySet(r.transform, r.Deleter);
            _container.Add(r);

            _hasPlacedInitialRobot = true;

            Debug.Log(
                $"[AI] Placed {robot.RobotName} for {robot.StartPrice}. " +
                $"Budget: {_budget.Money}/{_budget.MaxBudget}");
        }
        catch (Exception ex)
        {
            _budget.Add(robot.StartPrice);
            placed = false;
            Debug.LogException(ex);
        }
        finally
        {
            _isPlacing = false;

            if (placed && keepBuilding)
                ContinueBuildCycleAsync().Forget();
        }
    }
}