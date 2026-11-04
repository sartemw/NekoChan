using _1_Scripts.Infrastructure.Services;

namespace _1_Scripts.Infrastructure.UI.Services.Windows
{
  public interface IWindowService : IService
  {
    void Open(WindowId windowId);
  }
}