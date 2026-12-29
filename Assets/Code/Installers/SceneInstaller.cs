using System;
using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    [SerializeField] private RobotSeter _robotSeter;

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
        Container.BindInterfacesTo<AiBudget>().AsSingle();
        Container.BindInterfacesAndSelfTo<PlayerCombatProfileService>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<RobotAiBuildSystem>().AsSingle().NonLazy();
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