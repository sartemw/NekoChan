using System.Threading.Tasks;
using _1_Scripts.Infrastructure.Services;

namespace _1_Scripts.Infrastructure.UI.Services.Factory
{
  public interface IUIFactory: IService
  {
    Task CreateUIRoot();
    void CreateShop();
    void CreateLevelsProgress();
    Task CreateMainMenu();
    void CreateGameMenu();
    void CreateCheatsMenu();
  }
}