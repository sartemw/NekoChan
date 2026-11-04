using System.Threading.Tasks;
using _1_Scripts.Infrastructure.Factory;
using _1_Scripts.Infrastructure.Logic.Curtain;
using _1_Scripts.Infrastructure.Services.PersistentProgress;
using _1_Scripts.Infrastructure.Services.StaticData;
using _1_Scripts.Infrastructure.StaticData;
using UnityEngine.SceneManagement;
using Zenject;

namespace _1_Scripts.Infrastructure.States
{
    public class LoadCutsceneState: IPayloadedState<string>
    {
        private readonly SceneLoader _sceneLoader;
        private readonly GameStateMachine _stateMachine;
        private readonly LoadingCurtain _loadingCurtain;
        private readonly IGameFactory _gameFactory;
        private readonly IPersistentProgressService _progressService;
        private readonly IStaticDataService _staticData;

        public LoadCutsceneState(GameStateMachine stateMachine, SceneLoader sceneLoader,
            LoadingCurtain curtain, DiContainer diContainer)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
            _loadingCurtain = curtain;
            _gameFactory = diContainer.Resolve<IGameFactory>();
            _progressService = diContainer.Resolve<IPersistentProgressService>();
            _staticData = diContainer.Resolve<IStaticDataService>();
        }
        
        public void Enter(string sceneName)
        {
            _loadingCurtain.Show();
            
            _gameFactory.Cleanup();
            _gameFactory.WarmUp();
            
            _sceneLoader.Load(sceneName, OnLoaded);
        }

        private async void OnLoaded()
        {
            LevelStaticData levelData = LevelStaticData();
            
            await InitSpawners(levelData);
            InformProgressReaders();
            
            
            // LevelStaticData levelData = LevelStaticData();
            //
            // EventBus.Invoke(new LoadLevelSignals
            // {
            //     Music = levelData.Music
            // });

            _stateMachine.Enter<GameLoopState>();
        }

        public void Exit()
        {
            _loadingCurtain.Hide();
        }
        
        private void InformProgressReaders()
        {
            foreach (ISavedProgressReader progressReader in _gameFactory.ProgressReaders)
                progressReader.LoadProgress(_progressService.PlayerProgress);
        }
        
        private LevelStaticData LevelStaticData() => 
            _staticData.ForLevel(SceneManager.GetActiveScene().name);
        
        private async Task InitSpawners(LevelStaticData levelStaticData)
        {
            foreach (EnemySpawnerStaticData spawnerData in levelStaticData.EnemySpawners)
                await _gameFactory.CreateEnemySpawner(spawnerData.Id, spawnerData.Position, spawnerData.MonsterTypeId, levelStaticData.Cutscene);
        }
    }
}