using System.Collections.Generic;
using _1_Scripts.Infrastructure.AssetManagement;
using _1_Scripts.Infrastructure.Logic.Curtain;
using _1_Scripts.Infrastructure.Services.Ads;
using _1_Scripts.Infrastructure.Services.Analytics;
using _1_Scripts.Infrastructure.Services.Audio;
using _1_Scripts.Infrastructure.Services.GameStatus;
using _1_Scripts.Infrastructure.Services.Input;
using _1_Scripts.Infrastructure.Services.Localization;
using _1_Scripts.Infrastructure.Services.Parallax;
using _1_Scripts.Infrastructure.Services.PersistentConfig;
using _1_Scripts.Infrastructure.Services.PersistentProgress;
using _1_Scripts.Infrastructure.Services.Randomizer;
using _1_Scripts.Infrastructure.Services.StaticData;
using _1_Scripts.Infrastructure.States;
using _1_Scripts.Infrastructure.UI.Services.Factory;
using _1_Scripts.Infrastructure.UI.Services.Windows;
using UnityEngine;
using Zenject;

namespace _1_Scripts.Infrastructure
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
            //_inputService = ChangeInputService();
            _inputService = new HalfScreenInputService();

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

        private static IInputService ChangeInputService() =>
            Application.isEditor
                ? (IInputService) new StandaloneInputService()
                : new MobileInputService();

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