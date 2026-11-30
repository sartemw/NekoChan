using Infrastructure.Data;
using Infrastructure.Services.PersistentConfig;

namespace Infrastructure.Services.SaveLoad
{
  public interface ISaveLoadService : IService
  {
    void SaveProgress();
    PlayerProgress LoadProgress();

    public void SaveConfig();

    public ConfigData LoadConfig();
  }
}