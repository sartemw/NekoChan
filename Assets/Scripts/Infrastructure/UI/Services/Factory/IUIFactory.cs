using System.Threading.Tasks;
using Infrastructure.Services;

namespace Infrastructure.UI.Services.Factory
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