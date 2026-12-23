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

        //TryPlaceRobot();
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

        RobotData robot = GetCheapestRobot();

        if (robot == null)
            return;

        Cell cell = GetFreeCell(robot.RobotName);

        if (cell == null)
            return;

        if (_budget.TrySpend(robot.StartPrice) == false)
            return;

        _isPlacing = true;
        PlaceRobotAsync(robot, cell, keepBuilding).Forget();
    }

    private RobotData GetCheapestRobot()
    {
        RobotData cheapest = null;

        foreach (var robot in _catalog)
        {
            if (robot == null || robot.StartPrice > _budget.Money)
                continue;

            if (cheapest == null || robot.StartPrice < cheapest.StartPrice)
                cheapest = robot;
        }

        return cheapest;
    }

    private Cell GetFreeCell(RobotsName robotName)
    {
        Cell freeCell = null;

        foreach(Cell cell in _cellRegistry.Cells)
        {
            if (cell == null || cell.Side != RobotSide.Right)
                continue;

            if (cell.IsFree(robotName))
            {
                freeCell = cell;
                break;
            }
        }

        return freeCell;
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