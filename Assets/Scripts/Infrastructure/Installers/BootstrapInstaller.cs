using System.Collections.Generic;
using GameElements;
using Infrastructure.AssetManagement;
using Infrastructure.Factory;
using Infrastructure.Logic.Curtain;
using Infrastructure.Services.Ads;
using Infrastructure.Services.Analytics;
using Infrastructure.Services.Audio;
using Infrastructure.Services.GameStatus;
using Infrastructure.Services.Input;
using Infrastructure.Services.Localization;
using Infrastructure.Services.Parallax;
using Infrastructure.Services.PersistentConfig;
using Infrastructure.Services.PersistentProgress;
using Infrastructure.Services.Randomizer;
using Infrastructure.Services.StaticData;
using Infrastructure.States;
using Infrastructure.UI.Services.Factory;
using Infrastructure.UI.Services.Windows;
using UnityEngine;
using Zenject;

namespace Infrastructure
{
    public class BootstrapInstaller : MonoInstaller, IInitializable, ICoroutineRunner
    {
        public List<ISavedConfigReader> ConfigReaders { get; } = new List<ISavedConfigReader>();
        
        public LoadingCurtain CurtainPrefab;

        public Game _game;
        public IPersistentProgressService _persistentProgress;
        public IAnalyticsService _analyticsService;
        
        private IAssetProvider _assetProvider;
        private IStaticDataService _staticData;
        private IInputService _inputService;
        private IAdsService _adsService;
        private IRandomService _randomService;
        private IUIFactory _uiFactory;
        private IWindowService _windowService;
        private IAudioService _audioService;
        private ILocalizationService _localizationService;
        private IPersistentConfigService _persistentConfig;
        private IParallaxService _parallaxService;
        private IWallTeleportContainer _wallTeleportContainer;
        private ISpawner _spawner;
        private IGameFactory _gameFactory;

        private IGameStatusService _gameStatusService;

        public override void InstallBindings()
        {
            BindBootstrapInstaller();
            BindStaticDataService();

            BindAnalyticsService();
            BindAdsService();
            BindAssetProvider();
            BindInputService();
            BindRandomService();
            BindPersistentProgressService();
            BindPersistentConfigService();
            BindUIFactory();
            BindWindowService();
            BindAudioService();
            BindLocalizationService();
            BindParallaxService();
            BindWallTeleportContainer();

            BindGameFactory();

            BindSpawner();
        }

        private void BindBootstrapInstaller()
        {
            Container
                .BindInterfacesTo<BootstrapInstaller>()
                .FromInstance(this)
                .AsSingle();
        }

        #region Binding

        private void BindStaticDataService()
        {
            _staticData = new StaticDataService();

            Container.Bind<IStaticDataService>()
                .FromInstance(_staticData)
                .AsSingle();

            _staticData.Load();
        }

        private void BindAnalyticsService()
        {
            _analyticsService = new AnalyticsService();
            Container
                .Bind<IAnalyticsService>()
                .FromInstance(_analyticsService)
                .AsSingle();
            
            _analyticsService.Init();
        }

        private void BindAdsService()

        {
            _adsService = new AdsService(_analyticsService, _staticData.ForConfig().IsDebug);

            _adsService.Initialize();

            Container
                .Bind<IAdsService>()
                .FromInstance(_adsService)
                .AsSingle();
        }

        private void BindAssetProvider()
        {
            _assetProvider = new AssetProvider();

            Container.Bind<IAssetProvider>()
                .FromInstance(_assetProvider)
                .AsSingle();

            _assetProvider.Initialize();
        }

        private void BindInputService()
        {
            _inputService = ChangeInputService();
            //_inputService = new StandaloneInputService();

            Container
                .Bind<IInputService>()
                .FromInstance(_inputService)
                .AsSingle();
        }

        private void BindRandomService()
        {
            _randomService = new RandomService();
            Container
                .Bind<IRandomService>()
                .FromInstance(_randomService)
                .AsSingle();
        }

        private void BindPersistentProgressService()
        {
            _persistentProgress = new PersistentProgressService();
            Container
                .Bind<IPersistentProgressService>()
                .FromInstance(_persistentProgress)
                .AsSingle();
        }

        private void BindPersistentConfigService()
        {
            _persistentConfig = new PersistentConfigService()
            {
                ConfigReaders = ConfigReaders
            };
            
            Container
                .Bind<IPersistentConfigService>()
                .FromInstance(_persistentConfig)
                .AsSingle();
        }

        private void BindUIFactory()
        {
            _uiFactory = new UIFactory(_assetProvider, _staticData, _persistentProgress, _adsService, Container);
            Container
                .Bind<IUIFactory>()
                .FromInstance(_uiFactory)
                .AsSingle();
        }

        private void BindWindowService()
        {
            _windowService = new WindowService(_uiFactory);
            Container
                .Bind<IWindowService>()
                .FromInstance(_windowService)
                .AsSingle();
        }

        private void BindAudioService()
        {
            _audioService = new AudioService(_staticData.ForConfig(), _staticData);
            Register(_audioService);
            
            Container
                .Bind<IAudioService>()
                .FromInstance(_audioService)
                .AsSingle();
            _audioService.Init();
        }

        private void BindLocalizationService()
        {
            _localizationService = new LocalizationService(_staticData.ForConfig(), _analyticsService);
            Register(_localizationService);
            
            Container
                .Bind<ILocalizationService>()
                .FromInstance(_localizationService)
                .AsSingle();
        }

        private void BindParallaxService()
        {
            _parallaxService = new ParallaxService();
            
            Container
                .Bind<IParallaxService>()
                .FromInstance(_parallaxService)
                .AsSingle();
        }
        
        private void BindGameFactory()
        {
            _gameFactory = new GameFactory(Container);

            Container
                .Bind<IGameFactory>()
                .FromInstance(_gameFactory)
                .AsSingle();
        }

        private static IInputService ChangeInputService() =>
            Application.isEditor
                ? (IInputService) new StandaloneInputService()
                : new MobileInputService();



        private void BindWallTeleportContainer()
        {
            _wallTeleportContainer = new WallTeleportContainer();
            
            Container
                .Bind<IWallTeleportContainer>()
                .FromInstance(_wallTeleportContainer)
                .AsSingle();
        }

        private void BindSpawner()
        {
            _spawner = new Spawner(_staticData.ForLevel("0-1"), _gameFactory);
            
            Container
                .Bind<ISpawner>()
                .FromInstance(_spawner)
                .AsSingle();
        }
        #endregion

        public void Initialize() =>
            CreateGame();

        private void CreateGame()
        {
            _game = new Game(this
                , Instantiate(CurtainPrefab)
                , Container);
            Container.Bind<Game>().FromInstance(_game).AsSingle();

            _game.StateMachine.Enter<BootstrapState>();
        }

        private void Register(ISavedConfigReader configReader) => 
            ConfigReaders.Add(configReader);
    }
}