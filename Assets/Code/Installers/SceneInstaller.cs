using System;
using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    [SerializeField] private RobotSeter _robotSeter;
    [SerializeField] private AiDifficultyConfig _config;

    public override void InstallBindings()
    {
        BindFactory();
        BindCellDetector();
        BindCombatSystem();
        BindRobotContainer();
        BindRobotSeter();
        BindRobotTracker();
        BindCellRegistry();
        BindAi();
    }

    private void BindCellRegistry()
    {
        Container.Bind<CellRegistry>().AsSingle();
    }

    private void BindAi()
    {
        if (_config == null)
        {
            Debug.LogError(
                $"{nameof(SceneInstaller)}: {nameof(AiDifficultyConfig)} is not assigned",
                this);

            return;
        }

        Container.Bind<AiDifficultyConfig>().FromInstance(_config).AsSingle();
        Container.BindInterfacesTo<AiBudget>().AsSingle();
        Container.BindInterfacesAndSelfTo<RobotAiBuildSystem>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<PlayerCombatProfileService>().AsSingle().NonLazy();
    }

    private void BindRobotTracker()
    {
        Container.BindInterfacesTo<RobotTracker>().AsSingle().NonLazy();
    }

    private void BindRobotSeter()
    {
        Container.BindInterfacesTo<RobotSeter>().FromInstance(_robotSeter).AsSingle();
    }

    private void BindCombatSystem()
    {
        Container.BindInterfacesTo<CombatSystem>().AsSingle();
    }

    private void BindRobotContainer()
    {
        Container.BindInterfacesTo<RobotContainer>().AsSingle();
    }

    private void BindFactory()
    {
        Container.BindInterfacesTo<Factory>().AsSingle();
        Container.BindInterfacesAndSelfTo<ParticleFactory>().AsSingle();
        Container.BindInterfacesTo<RobotFactory>().AsSingle();
    }

    private void BindCellDetector()
    {
        Container.BindInterfacesTo<CellDetector>().AsSingle();
    }
}