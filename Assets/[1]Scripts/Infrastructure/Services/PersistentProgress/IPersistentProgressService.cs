using _1_Scripts.Infrastructure.Data;

namespace _1_Scripts.Infrastructure.Services.PersistentProgress
{
  public interface IPersistentProgressService : IService
  {
    PlayerProgress PlayerProgress { get; set; }
  }
}