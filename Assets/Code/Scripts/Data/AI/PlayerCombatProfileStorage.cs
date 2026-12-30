using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    menuName = "Data/AI/" + nameof(PlayerCombatProfileStorage),
    fileName = nameof(PlayerCombatProfileStorage))]
public class PlayerCombatProfileStorage : ScriptableObject
{
    [Header("Снимки профиля игрока")]
    [Tooltip("Сколько последних боёв хранится для расчёта среднего профиля")]
    [SerializeField, Min(1)] private int _maxSnapshots = 5;

    [Tooltip("Последние снимки состава игрока на начало боя. Старые вытесняются новыми")]
    [SerializeField] private PlayerCombatProfileData[] _snapshots =
        Array.Empty<PlayerCombatProfileData>();

    public IReadOnlyList<PlayerCombatProfileData> Snapshots => _snapshots;
    public int SnapshotCount => _snapshots?.Length ?? 0;
    public int MaxSnapshots => Mathf.Max(1, _maxSnapshots);

    public void Load()
    {
        NormalizeSnapshots();

        // TODO: позже загрузить _snapshots из реального сохранения.
        Debug.Log(
            $"[AI] Player profile snapshots loaded from SO storage: " +
            $"{_snapshots.Length}/{MaxSnapshots}");
    }

    public void Save(PlayerCombatProfileData profile)
    {
        if (profile == null)
            return;

        NormalizeSnapshots();

        int maxSnapshots = MaxSnapshots;
        int keptCount = Mathf.Min(_snapshots.Length, maxSnapshots - 1);
        int firstKeptIndex = _snapshots.Length - keptCount;
        PlayerCombatProfileData[] updated = new PlayerCombatProfileData[keptCount + 1];

        for (int i = 0; i < keptCount; i++)
        {
            PlayerCombatProfileData snapshot = _snapshots[firstKeptIndex + i];
            updated[i] = snapshot != null ? snapshot.Clone() : null;
        }

        updated[keptCount] = profile.Clone();
        _snapshots = updated;

        // TODO: позже сохранить _snapshots в реальное хранилище.
        Debug.Log(
            $"[AI] Player profile snapshot saved to SO storage: {profile}. " +
            $"Snapshots: {_snapshots.Length}/{MaxSnapshots}");
    }

    public PlayerCombatProfileData GetAverageProfile()
    {
        NormalizeSnapshots();
        return PlayerCombatProfileData.Average(_snapshots);
    }

    private void NormalizeSnapshots()
    {
        if (_snapshots == null)
        {
            _snapshots = Array.Empty<PlayerCombatProfileData>();
            return;
        }

        int maxSnapshots = MaxSnapshots;
        int startIndex = Mathf.Max(0, _snapshots.Length - maxSnapshots);
        bool needsCleanup = startIndex > 0;

        if (needsCleanup == false)
        {
            for (int i = 0; i < _snapshots.Length; i++)
            {
                if (_snapshots[i] == null)
                {
                    needsCleanup = true;
                    break;
                }
            }
        }

        if (needsCleanup == false)
            return;

        List<PlayerCombatProfileData> validSnapshots =
            new List<PlayerCombatProfileData>(maxSnapshots);

        for (int i = startIndex; i < _snapshots.Length; i++)
        {
            if (_snapshots[i] != null)
                validSnapshots.Add(_snapshots[i]);
        }

        _snapshots = validSnapshots.ToArray();
    }

    private void OnValidate()
    {
        _maxSnapshots = Mathf.Max(1, _maxSnapshots);
        NormalizeSnapshots();
    }
}
