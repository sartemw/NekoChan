using _1_Scripts.Infrastructure.Data;

namespace _1_Scripts.Infrastructure.Services.PersistentProgress
{
  public interface ISavedProgress : ISavedProgressReader
  {
    void UpdateProgress(PlayerProgress progress);
  }
  
  
}