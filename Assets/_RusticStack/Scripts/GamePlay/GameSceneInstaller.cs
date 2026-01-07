using Zenject;
using RusticStack.Constant;
using UnityEngine;

public class GameSceneInstaller : MonoInstaller
{
    public GameConstants gameConstants;

    public override void InstallBindings()
    {
        
        Container.Bind<GameConstants>().FromInstance(gameConstants).AsSingle();
        Container.Bind<DataManager>().FromComponentInHierarchy().AsSingle();
    }
}
