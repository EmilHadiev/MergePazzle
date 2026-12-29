using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GlobalInstaller : MonoInstaller
{
    [SerializeField] private RobotData[] _robotsData;
    [SerializeField] private AiDifficultyConfig _config;
    [SerializeField] private PlayerCombatProfileStorage _profileStorage;

    public override void InstallBindings()
    {
        BindAddressablesService();
        BindRobotsData();
        BindMoneyStorage();
        BindEnvirData();
        BindAi();
    }

    private void BindAi()
    {
        if (_config == null)
        {
            Debug.LogError(
                $"{nameof(GlobalInstaller)}: {nameof(AiDifficultyConfig)} is not assigned",
                this);
        }
        else
        {
            Container.Bind<AiDifficultyConfig>().FromInstance(_config).AsSingle();
        }

        if (_profileStorage == null)
        {
            Debug.LogError(
                $"{nameof(GlobalInstaller)}: {nameof(PlayerCombatProfileStorage)} is not assigned",
                this);
        }
        else
        {
            Container.Bind<PlayerCombatProfileStorage>()
                .FromInstance(_profileStorage)
                .AsSingle();
        }
    }

    private void BindEnvirData()
    {
        Container.BindInterfacesTo<EnvirData>().AsSingle();
    }

    private void BindMoneyStorage()
    {
        Container.BindInterfacesTo<CoinsStorage>().AsSingle();
        Container.BindInterfacesTo<GemsStorage>().AsSingle();
    }

    private void BindRobotsData()
    {
        var robotsData = new List<RobotData>(_robotsData.Length);

        for (int i = 0; i < _robotsData.Length; i++)
        {
            var data = Instantiate(_robotsData[i]);
            robotsData.Add(data);
        }

        Container.Bind<IEnumerable<RobotData>>().FromInstance(robotsData).AsSingle();
    }

    private void BindAddressablesService()
    {
        Container.BindInterfacesTo<AddressablesCache<UnityEngine.Object>>().AsSingle();
    }
}