using _1_Scripts.Infrastructure.StaticData;
using _1_Scripts.Infrastructure.StaticData.Windows;
using _1_Scripts.Infrastructure.UI.Services.Windows;
using _Project.CodeBase.StaticData;

namespace _1_Scripts.Infrastructure.Services.StaticData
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