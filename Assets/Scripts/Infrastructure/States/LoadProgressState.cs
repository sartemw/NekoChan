using Infrastructure.Data;
using Infrastructure.Services.PersistentConfig;
using Infrastructure.Services.PersistentProgress;
using Infrastructure.Services.SaveLoad;
using Infrastructure.Services.StaticData;
using Infrastructure.StaticData;
using UnityEngine;
using UnityEngine.Localization.Settings;
using Zenject;

namespace Infrastructure.States
{
    public class LoadProgressState : IPayloadedState<string>
    {
        private const string InitialLevel2 = "Cs_1";
        
        private readonly GameStateMachine _stateMachine;
        private readonly IPersistentProgressService _progressService;
        private readonly ISaveLoadService _saveLoadProgress;
        private readonly IPersistentConfigService _configService;
        private readonly IStaticDataService _staticDataService;
        private readonly ConfigStaticData _config;

        public LoadProgressState(GameStateMachine stateMachine, DiContainer diContainer)
        {
            _stateMachine = stateMachine;
            _progressService = diContainer.Resolve<IPersistentProgressService>();
            _saveLoadProgress = diContainer.Resolve<ISaveLoadService>();
            _configService = diContainer.Resolve<IPersistentConfigService>();
            _staticDataService = diContainer.Resolve<IStaticDataService>();
            
            _config = _staticDataService.ForConfig();
        }

        public void Enter(string sceneName)
        {
            LoadProgressOrInitNew();
            
            sceneName = _config.GetScene();
            if (sceneName == "MainMenu")
                _stateMachine.Enter<LoadMainMenuState, string>(sceneName);
            else
                _stateMachine.Enter<LoadLevelState, string>(sceneName);
            //    _stateMachine.Enter<LoadLevelState, string>("0-1");
            
            //_stateMachine.Enter<LoadCutsceneState, string>(InitialLevel2);
        }
        
        public void Exit()
        {
        }

        private void LoadProgressOrInitNew()
        {
            _configService.ConfigData = 
                _saveLoadProgress.LoadConfig()
                ?? NewConfig();

            InformConfigReaders();
            
            _progressService.PlayerProgress = 
                _saveLoadProgress.LoadProgress() 
                ?? NewProgress();
        }

        private void InformConfigReaders()
        {
            foreach (ISavedConfigReader configReader in _configService.ConfigReaders)
                configReader.LoadConfig(_configService.ConfigData);
        }
        
        private ConfigData NewConfig()
        {
            var config = new ConfigData();
            config.Sound = true;
            config.Language = LocalizationSettings.SelectedLocale.Identifier.ToString();
            return config;
        }

        private PlayerProgress NewProgress()
        {
            var progress =  new PlayerProgress(initialLevel: "0-1");
            
            SetupDefaultHero(progress);
            
            progress.GameProgressData.CurrentLevel = 1;

            return progress;
        }

        private void SetupDefaultHero(PlayerProgress progress)
        {
            HeroStaticData heroStats = _staticDataService.ForHero(HeroTypeId.NekoChan);
            progress.HeroState.MaxHP = heroStats.Hp;
            progress.HeroState.CurrentHP = heroStats.Hp;
            progress.HeroStats.Damage = heroStats.Damage;
            progress.HeroStats.DamageRadius = heroStats.Cleavage;
            progress.HeroState.ResetHP();
        }
    }
}