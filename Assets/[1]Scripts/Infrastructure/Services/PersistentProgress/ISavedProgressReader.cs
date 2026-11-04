using _1_Scripts.Infrastructure.Data;

namespace _1_Scripts.Infrastructure.Services.PersistentProgress
{
  public interface ISavedProgressReader
  {
    void LoadProgress(PlayerProgress progress);
  }
}