using _1_Scripts.Infrastructure.Data;
using _1_Scripts.Infrastructure.Services.PersistentConfig;

namespace _1_Scripts.Infrastructure.Services.SaveLoad
{
  public interface ISaveLoadService : IService
  {
    void SaveProgress();
    PlayerProgress LoadProgress();

    public void SaveConfig();

    public ConfigData LoadConfig();
  }
}