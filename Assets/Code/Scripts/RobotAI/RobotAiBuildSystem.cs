using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class RobotAiBuildSystem : IInitializable, IDisposable
{
    private readonly AiDifficultyConfig _config;
    private readonly IAiBudget _budget;
    private readonly ICombatSystem _combatSystem;
    private readonly IRobotFactory _factory;
    private readonly IRobotContainer _container;
    private readonly CellRegistry _cellRegistry;
    private readonly IEnumerable<RobotData> _catalog;

    private bool _isPlacing;
    private bool _hasPlacedInitialRobot;

    private bool _hasActiveCombat;

    public RobotAiBuildSystem(AiDifficultyConfig config, IAiBudget budget, ICombatSystem combat, 
        IRobotFactory factory, IRobotContainer container, 
        CellRegistry registry, IEnumerable<RobotData> data)
    {
        _config = config;
        _budget = budget;
        _combatSystem = combat;
        _factory = factory;
        _container = container;
        _cellRegistry = registry;
        _catalog = data;
    }

    public void Initialize()
    {
        Debug.Log($"[AI] Difficulty: {_config.Difficulty}, budget: {_budget.Money}/{_budget.MaxBudget}");
        _combatSystem.CombatStarted += OnCombatStarted;
        _combatSystem.CombatEnded += OnCombatEnded;
        _cellRegistry.Changed += OnCellsChanged;

        TryPlaceRobot();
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

        TryPlaceRobot();
    }

    private void TryPlaceRobot(bool keepBuilding = false)
    {
        if (_isPlacing)
            return;

        if (CountAiRobots() >= _config.MaxRobots)
            return;

        RobotData robot = GetBestRobot(GetRequiredAttackType());

        if (robot == null)
            return;

        Cell cell = GetBestCell(robot);

        if (cell == null)
            return;

        if (_budget.TrySpend(robot.StartPrice) == false)
            return;

        _isPlacing = true;
        PlaceRobotAsync(robot, cell, keepBuilding).Forget();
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

    private AttackType? GetRequiredAttackType()
    {
        if (CountAiRobots(AttackType.Melee) < _config.MinMelee)
            return AttackType.Melee;

        if (CountAiRobots(AttackType.Range) < _config.MinRanged)
            return AttackType.Range;

        return null;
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

    private RobotData GetBestRobot(AttackType? requiredType)
    {
        var candidates = new List<RobotData>();

        foreach (var robot in _catalog)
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

        candidates.Sort((a, b) => GetEfficiency(b).CompareTo(GetEfficiency(a)));

        int poolSize = Mathf.Min(_config.ChoicePoolSize, candidates.Count);
        return candidates[UnityEngine.Random.Range(0, poolSize)];
    }

    private float GetEfficiency(RobotData robot)
    {
        float damagePerSecond = robot.StartDamage * robot.StartAttackSpeed;
        float value = robot.StartHealth + damagePerSecond;
        return value / Mathf.Max(1, robot.StartPrice);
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
        TryPlaceRobot(true);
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
                TryPlaceRobot(true);
        }
    }
}