using System.Collections.Generic;
using System.Linq;
using _1_Scripts.Infrastructure.StaticData;
using _1_Scripts.Infrastructure.StaticData.Windows;
using _1_Scripts.Infrastructure.UI.Services.Windows;
using _Project.CodeBase.StaticData;
using UnityEngine;

namespace _1_Scripts.Infrastructure.Services.StaticData
{
  public class StaticDataService : IStaticDataService
  {
    private const string ConfigDataPath = "Static Data/Config/ConfigData";
    private const string AudioDataPath = "Static Data/Audio/AudioData";
    private const string MonstersDataPath = "Static Data/Monsters";
    private const string LevelsDataPath = "Static Data/Levels";
    private const string StaticDataWindowPath = "Static Data/UI/WindowStaticData";
    private const string HeroDataPath = "Static Data/Heroes";

    private ConfigStaticData _config;
    private AudioStaticData _audio;
    private Dictionary<MonsterTypeId, MonsterStaticData> _monsters;
    private Dictionary<string, LevelStaticData> _levels;
    private Dictionary<WindowId, WindowConfig> _windowConfigs;
    private Dictionary<HeroTypeId, HeroStaticData> _hero;


    public void Load()
    {
      _config = Resources.Load<ConfigStaticData>(ConfigDataPath);
      
      _audio = Resources.Load<AudioStaticData>(AudioDataPath);

      _hero = Resources
        .LoadAll<HeroStaticData>(HeroDataPath)
        .ToDictionary(x => x.HeroTypeId, x => x);
      
      _monsters = Resources
        .LoadAll<MonsterStaticData>(MonstersDataPath)
        .ToDictionary(x => x.MonsterTypeId, x => x);

      _levels = Resources
        .LoadAll<LevelStaticData>(LevelsDataPath)
        .ToDictionary(x => x.LevelKey, x => x);

      _windowConfigs = Resources
        .Load<WindowStaticData>(StaticDataWindowPath)
        .Configs
        .ToDictionary(x => x.WindowId, x => x);
    }

    public ConfigStaticData ForConfig() =>
      _config;
    
    public AudioStaticData ForAudio() =>
      _audio;
    
    public HeroStaticData ForHero(HeroTypeId typeId) =>
      _hero.TryGetValue(typeId, out HeroStaticData staticData)
        ? staticData
        : null;
    
    public MonsterStaticData ForMonster(MonsterTypeId typeId) =>
      _monsters.TryGetValue(typeId, out MonsterStaticData staticData)
        ? staticData
        : null;

    public LevelStaticData ForLevel(string sceneKey) =>
      _levels.TryGetValue(sceneKey, out LevelStaticData staticData)
        ? staticData
        : null;

    public WindowConfig ForWindow(WindowId windowId) =>
      _windowConfigs.TryGetValue(windowId, out WindowConfig windowConfig)
        ? windowConfig
        : null;
  }
}