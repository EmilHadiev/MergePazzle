using System;
using UnityEngine;
using Zenject;

public class PlayerCombatProfileService : IInitializable, IDisposable
{
    private readonly IRobotContainer _container;
    private readonly ICombatSystem _combatSystem;
    private readonly PlayerCombatProfileStorage _storage;

    public PlayerCombatProfileData Current { get; private set; }
    public int SnapshotCount => _storage.SnapshotCount;

    public PlayerCombatProfileService(
        IRobotContainer container,
        ICombatSystem combatSystem,
        PlayerCombatProfileStorage storage)
    {
        _container = container;
        _combatSystem = combatSystem;
        _storage = storage;
        _storage.Load();
        Current = _storage.GetAverageProfile();
    }

    public void Initialize()
    {
        _combatSystem.CombatStarted += OnCombatStarted;
    }

    public void Dispose()
    {
        _combatSystem.CombatStarted -= OnCombatStarted;
    }

    private PlayerCombatProfileData CollectSnapshot()
    {
        PlayerCombatProfileData profile = new PlayerCombatProfileData();

        foreach (IRobot robot in _container.Robots)
        {
            if (robot == null || robot.Side != RobotSide.Left || robot.Data == null)
                continue;

            profile.Add(robot);
        }

        return profile;
    }

    private void OnCombatStarted()
    {
        PlayerCombatProfileData snapshot = CollectSnapshot();
        _storage.Save(snapshot);
        Current = _storage.GetAverageProfile();

        Debug.Log(
            $"[AI] Player profile before battle: {snapshot}. " +
            $"Average profile for AI: {Current} (snapshots: {_storage.SnapshotCount})");
    }
}
