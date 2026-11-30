using Infrastructure.StaticData;
using Infrastructure.StaticData.Windows;
using Infrastructure.UI.Services.Windows;

namespace Infrastructure.Services.StaticData
{
  public interface IStaticDataService : IService
  {
    void Load();
    ConfigStaticData ForConfig();
    AudioStaticData ForAudio();
    HeroStaticData ForHero(HeroTypeId typeId);
    MonsterStaticData ForMonster(MonsterTypeId typeId);
    LevelStaticData ForLevel(string sceneKey);
    WindowConfig ForWindow(WindowId shop);
  }
}