using System.Threading.Tasks;
using _1_Scripts.Infrastructure.AssetManagement;
using _1_Scripts.Infrastructure.Factory;
using _1_Scripts.Infrastructure.Services.Ads;
using _1_Scripts.Infrastructure.Services.Analytics;
using _1_Scripts.Infrastructure.Services.Audio;
using _1_Scripts.Infrastructure.Services.Localization;
using _1_Scripts.Infrastructure.Services.PersistentProgress;
using _1_Scripts.Infrastructure.Services.SaveLoad;
using _1_Scripts.Infrastructure.Services.StaticData;
using _1_Scripts.Infrastructure.StaticData.Windows;
using _1_Scripts.Infrastructure.UI.Elements;
using _1_Scripts.Infrastructure.UI.Services.Windows;
using _1_Scripts.Infrastructure.UI.Windows;
using _1_Scripts.Infrastructure.UI.Windows.LevelsProgress;
using _1_Scripts.Infrastructure.UI.Windows.Shop;
using UnityEngine;
using Zenject;

namespace _1_Scripts.Infrastructure.UI.Services.Factory
{
  public class UIFactory : IUIFactory
  {
    private const string UIRootPath = "UIRoot";
    
    private readonly IAssetProvider _assets;
    private readonly IStaticDataService _staticData;
    private readonly IPersistentProgressService _progressService;
    private readonly IAdsService _adsService;
    private readonly DiContainer _container;

    private Transform _uiRoot;

    public UIFactory(IAssetProvider assets, IStaticDataService staticData, IPersistentProgressService progressService,
      IAdsService adsService, DiContainer container)
    {
      _container = container;
      _assets = assets;
      _staticData = staticData;
      _progressService = progressService;
      _adsService = adsService;
    }

    public void CreateLevelsProgress()
    {
      WindowConfig config = _staticData.ForWindow(WindowId.SelectLevels);
      SelectLevelsWindow window = Object.Instantiate(config.Template, _uiRoot) as SelectLevelsWindow;
      window.Construct(_progressService, _container.Resolve<Game>().StateMachine, _container.Resolve<SceneLoader>());
    }

    public Task CreateMainMenu()
    {
      WindowConfig config = _staticData.ForWindow(WindowId.MainMenu);
      MainMenu window =  Object.Instantiate(config.Template, _uiRoot) as MainMenu;
      
      window.Construct(_progressService, _container.Resolve<Game>().StateMachine, _staticData.ForConfig(), _container.Resolve<ISaveLoadService>());
      
      foreach (OpenWindowButton openWindowButton in window.GetComponentsInChildren<OpenWindowButton>())
        openWindowButton.Init(_container.Resolve<IWindowService>(), _container.Resolve<IAnalyticsService>(), _container.Resolve<IAudioService>());
      return Task.CompletedTask;
    }

    public void CreateGameMenu()
    {
      WindowConfig config = _staticData.ForWindow(WindowId.GameMenu);
      GameMenuWindow window = Object.Instantiate(config.Template, _uiRoot) as GameMenuWindow;
      window.Construct(_progressService,
        _container.Resolve<Game>().StateMachine,
        _staticData.ForConfig(),
        _container.Resolve<ILocalizationService>(),
        _container.Resolve<ISaveLoadService>(),
        _container.Resolve<IAudioService>());
      
      foreach (OpenWindowButton openWindowButton in window.GetComponentsInChildren<OpenWindowButton>())
        openWindowButton.Init(_container.Resolve<IWindowService>(), _container.Resolve<IAnalyticsService>(), _container.Resolve<IAudioService>());
    }

    public void CreateCheatsMenu()
    {
      WindowConfig config = _staticData.ForWindow(WindowId.CheatsMenu);
      CheatsWindow window = Object.Instantiate(config.Template, _uiRoot) as CheatsWindow;
      window.Construct(_progressService, _staticData, _container.Resolve<IGameFactory>().HeroGameObject);
    }

    public void CreateShop()
    {
      WindowConfig config = _staticData.ForWindow(WindowId.Shop);
      ShopWindow window = Object.Instantiate(config.Template, _uiRoot) as ShopWindow;
      window.Construct(_adsService,_progressService);
    }

    public async Task CreateUIRoot()
    {
      GameObject result = await _assets.Instantiate(UIRootPath);
      _uiRoot = result.transform;
    }
  }
}