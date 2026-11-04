using _1_Scripts.Infrastructure.Data;

namespace _1_Scripts.Infrastructure.Services.PersistentProgress
{
  public class PersistentProgressService : IPersistentProgressService
  {
    public PlayerProgress PlayerProgress { get; set; }
  }
}