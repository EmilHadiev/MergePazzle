using System;
using UnityEngine;
using Zenject;

public class PlayerCombatProfileService : IInitializable, IDisposable
{
    private readonly IRobotContainer _container;
    private readonly ICombatSystem _combatSystem;
    private readonly PlayerCombatProfileStorage _storage;

    public PlayerCombatProfileData Current { get; private set; }

    public PlayerCombatProfileService(
        IRobotContainer container,
        ICombatSystem combatSystem,
        PlayerCombatProfileStorage storage)
    {
        _container = container;
        _combatSystem = combatSystem;
        _storage = storage;
        Current = _storage.Load();
    }

    public void Initialize()
    {
        _combatSystem.CombatStarted += OnCombatStarted;
    }

    public void Dispose()
    {
        _combatSystem.CombatStarted -= OnCombatStarted;
    }

    public void Refresh()
    {
        PlayerCombatProfileData profile = new PlayerCombatProfileData();

        foreach (IRobot robot in _container.Robots)
        {
            if (robot == null || robot.Side != RobotSide.Left || robot.Data == null)
                continue;

            profile.Add(robot);
        }

        Current = profile;
    }

    private void OnCombatStarted()
    {
        Refresh();
        _storage.Save(Current);
        Debug.Log($"[AI] Player profile before battle: {Current}");
    }
}