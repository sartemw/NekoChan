using _1_Scripts.Infrastructure.Events;
using _1_Scripts.Infrastructure.Services.Analytics;
using _1_Scripts.Infrastructure.Services.Audio;
using _1_Scripts.Infrastructure.UI.Services.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace _1_Scripts.Infrastructure.UI.Elements
{
  public class OpenWindowButton : MonoBehaviour
  {
    public Button Button;
    public WindowId WindowId;
    
    protected IAudioService _audioService;

    private IWindowService _windowService;
    private IAnalyticsService _analyticsService;


    public void Init(IWindowService windowService, IAnalyticsService analyticsService, IAudioService audioService)
    {
      _audioService = audioService;
      _windowService = windowService;
      _analyticsService = analyticsService;
    }

    private void Awake() => 
      Button.onClick.AddListener(Open);

    private void Open()
    {
      _analyticsService.SendWindow($"Open window \"{WindowId.ToString()}\"");
      _audioService.PlayOpenWindow();
      
      EventBus.Invoke(new ChangeLevelsButtonClickSignal());
      _windowService.Open(WindowId);
    }
  }
}