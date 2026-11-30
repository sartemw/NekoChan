using System.Threading.Tasks;
using Infrastructure.Factory;
using Infrastructure.Logic.Curtain;
using Infrastructure.Services.Analytics;
using Infrastructure.Services.PersistentProgress;
using Infrastructure.UI.Services.Factory;
using UnityEngine;
using Zenject;

namespace Infrastructure.States
{
    public class LoadMainMenuState : IPayloadedState<string>
    {
        private readonly IUIFactory _uiFactory;
        private readonly SceneLoader _sceneLoader;
        private GameStateMachine _stateMachine;
        private LoadingCurtain _loadingCurtain;
        private IGameFactory _gameFactory;
        private IPersistentProgressService _progressService;
        private IAnalyticsService _analyticsService;

        public LoadMainMenuState(GameStateMachine stateMachine, SceneLoader sceneLoader,
            LoadingCurtain curtain, DiContainer diContainer)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
            _loadingCurtain = curtain;
            _progressService = diContainer.Resolve<IPersistentProgressService>();
            _uiFactory = diContainer.Resolve<IUIFactory>();
            _gameFactory = diContainer.Resolve<IGameFactory>();
            _analyticsService = diContainer.Resolve<IAnalyticsService>();
        }

        public void Enter(string sceneName)
        {
            _loadingCurtain.Show();
            _gameFactory.Cleanup();
            _gameFactory.WarmUp();

            _sceneLoader.Load(sceneName, OnLoaded);
            _analyticsService.Send("Load MainMenu");
        }

        public void Exit() => 
            _loadingCurtain.Hide();

        private async void OnLoaded()
        {
            await InitUIRoot();
            await InitMainMenu();
            
            InformProgressReaders();
            
            _stateMachine.Enter<GameLoopState>();
        }

        private void InformProgressReaders()
        {
            foreach (ISavedProgressReader progressReader in _gameFactory.ProgressReaders)
                progressReader.LoadProgress(_progressService.PlayerProgress);
        }
        
        
        private async Task InitMainMenu() => 
            await _uiFactory.CreateMainMenu();

        private async Task InitUIRoot() => 
            await _uiFactory.CreateUIRoot();
    }
}