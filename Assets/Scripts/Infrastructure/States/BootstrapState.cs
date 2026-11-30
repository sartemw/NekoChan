using Infrastructure.Events;
using Infrastructure.Factory;
using Infrastructure.Services.PersistentConfig;
using Infrastructure.Services.PersistentProgress;
using Infrastructure.Services.SaveLoad;
using Zenject;

namespace Infrastructure.States
{
  public class BootstrapState : IState
  {
    private const string InitialLevel = "MainMenu";

    private readonly GameStateMachine _stateMachine;
    private readonly SceneLoader _sceneLoader;
    private readonly DiContainer _diContainer;

    public BootstrapState(GameStateMachine stateMachine, SceneLoader sceneLoader,
      DiContainer diContainer)
    {
      _diContainer = diContainer;
      _stateMachine = stateMachine;
      _sceneLoader = sceneLoader;
      
      RegisterServices();
    }

    public void Enter() => 
      EnterLoadLevel();

    public void Exit() {}

      private void RegisterServices()
    {
      BindStateMachine();
      BindGameFactory();
      BindSaveLoadService();
      
      EventBus.Invoke(new BootstrapFinishedSignal());
    }

      private void BindStateMachine()
      {
        _diContainer
          .Bind<IGameStateMachine>()
          .FromInstance(_stateMachine)
          .AsSingle();
      }
      private void BindGameFactory()
    {
      IGameFactory gameFactory = new GameFactory
      (_diContainer);

      _diContainer
        .Bind<IGameFactory>()
        .FromInstance(gameFactory)
        .AsSingle();
    }
      private void BindSaveLoadService()
    {
      ISaveLoadService saveLoadService = new SaveLoadService(
        _diContainer.Resolve<IPersistentProgressService>(),
        _diContainer.Resolve<IGameFactory>(),
        _diContainer.Resolve<IPersistentConfigService>());

      _diContainer
        .Bind<ISaveLoadService>()
        .FromInstance(saveLoadService)
        .AsSingle();
    }

    private void EnterLoadLevel() =>
      _stateMachine.Enter<LoadProgressState, string>(InitialLevel);
  }
}