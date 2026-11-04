using _1_Scripts.Infrastructure.Logic.Curtain;
using _1_Scripts.Infrastructure.States;
using Zenject;

namespace _1_Scripts.Infrastructure
{
  public class Game
  {
    public GameStateMachine StateMachine;

    public Game(ICoroutineRunner coroutineRunner, LoadingCurtain curtain, DiContainer diContainer) => 
      StateMachine = new GameStateMachine(InitSceneLoader(coroutineRunner, diContainer), curtain, diContainer);

    private static SceneLoader InitSceneLoader(ICoroutineRunner coroutineRunner, DiContainer diContainer)
    {
      SceneLoader sceneLoader = new SceneLoader(coroutineRunner);
      diContainer.Bind<SceneLoader>().FromInstance(sceneLoader).AsSingle();
      return sceneLoader;
    }
  }
}