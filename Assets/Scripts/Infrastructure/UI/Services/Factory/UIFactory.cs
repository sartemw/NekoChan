using System.Threading.Tasks;
using Infrastructure.AssetManagement;
using Infrastructure.Factory;
using Infrastructure.Services.Ads;
using Infrastructure.Services.Analytics;
using Infrastructure.Services.Audio;
using Infrastructure.Services.Localization;
using Infrastructure.Services.PersistentProgress;
using Infrastructure.Services.SaveLoad;
using Infrastructure.Services.StaticData;
using Infrastructure.StaticData.Windows;
using Infrastructure.UI.Elements;
using Infrastructure.UI.Services.Windows;
using Infrastructure.UI.Windows;
using Infrastructure.UI.Windows.LevelsProgress;
using Infrastructure.UI.Windows.Shop;
using UnityEngine;
using Zenject;

namespace Infrastructure.UI.Services.Factory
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