using UnityEngine;
using Zenject;
using RusticStack.Constant;

public class SceneContextInstaller : MonoInstaller
{
    [SerializeField] GameConstants gameConstants;
    [SerializeField] AppConstants appConstants;
    public override void InstallBindings()
    {
        Container.Bind<GameConstants>().FromInstance(gameConstants).AsSingle();
        Container.Bind<AppConstants>().FromInstance(appConstants).AsSingle();
        
        // Container.Bind<AppStateManager>().FromComponentInHierarchy().AsSingle().NonLazy();
    }
    
}