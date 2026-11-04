using _1_Scripts.Infrastructure.Data;
using _1_Scripts.Infrastructure.Services.PersistentProgress;
using UnityEngine;
using UnityEngine.UI;

namespace _1_Scripts.Infrastructure.UI.Windows
{
  public abstract class WindowBase : MonoBehaviour
  {
    [SerializeField] protected Button CloseButton;
    
    protected IPersistentProgressService ProgressService;
    protected PlayerProgress Progress => ProgressService.PlayerProgress;

    protected void Construct(IPersistentProgressService progressService)
    {
      ProgressService = progressService;
    }

    private void Awake() => 
      OnAwake();

    private void Start()
    {
      Initialize();
      SubscribeUpdates();
    }

    private void OnDestroy() => 
      Cleanup();

    protected virtual void OnAwake() => 
      CloseButton.onClick.AddListener(()=>
      {
        Destroy(gameObject);
      });

    protected virtual void Initialize(){}
    protected virtual void SubscribeUpdates(){}
    protected virtual void Cleanup(){}
  }
}